using System.Text.Json;
using System.Text.RegularExpressions;
using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;
using SkiaSharp;

namespace ArtGrader.Core.Tests;

public class GradingResponseValidatorTests
{
    private static readonly Guid A = Guid.NewGuid();
    private static readonly Guid B = Guid.NewGuid();
    private static readonly Dictionary<string, Guid> Keys = new() { ["K1"] = A, ["K2"] = B };
    private static readonly string[] Strengths = ["Tiefe", " "];
    private static readonly string[] NextSteps = ["Sorgfalt"];

    private static string Json(params object[] criteria) =>
        JsonSerializer.Serialize(
            new
            {
                description = "A city.",
                criteria,
                overallComment = "Gut gemacht.",
                strengths = Strengths,
                nextSteps = NextSteps,
            }
        );

    private static object C(string id, string level = "met", string confidence = "high") =>
        new
        {
            criterionId = id,
            level,
            justification = " Begründung ",
            confidence,
        };

    [Fact]
    public void Valid_response_is_mapped_to_criterion_ids()
    {
        var result = GradingResponseValidator.Parse(
            Json(C("K1", "exceeded"), C("k2", "not", "low")),
            Keys
        );

        Assert.Collection(
            result.Criteria,
            a =>
            {
                Assert.Equal(A, a.CriterionId);
                Assert.Equal(Level.Exceeded, a.Level);
                Assert.Equal("Begründung", a.Justification);
            },
            b =>
            {
                Assert.Equal(B, b.CriterionId);
                Assert.Equal(Level.NotMet, b.Level);
                Assert.Equal(Confidence.Low, b.Confidence);
            }
        );
        Assert.Equal(["Tiefe"], result.Strengths);
    }

    [Fact]
    public void Level_between_two_levels_is_read_and_never_above_exceeded()
    {
        var json = Json(
            new
            {
                criterionId = "K1",
                level = "partly",
                between = true,
                justification = "",
                confidence = "medium",
            },
            new
            {
                criterionId = "K2",
                level = "exceeded",
                between = true,
                justification = "",
                confidence = "medium",
            }
        );

        var result = GradingResponseValidator.Parse(json, Keys);

        Assert.True(result.Criteria[0].Between);
        Assert.False(result.Criteria[1].Between);
        Assert.False(
            GradingResponseValidator.Parse(Json(C("K1"), C("K2")), Keys).Criteria[0].Between
        );
    }

    [Fact]
    public void Missing_criterion_is_rejected()
    {
        var ex = Assert.Throws<ModelException>(() =>
            GradingResponseValidator.Parse(Json(C("K1")), Keys)
        );
        Assert.Contains("K2", ex.Message);
    }

    [Fact]
    public void Duplicate_criterion_is_rejected()
    {
        Assert.Throws<ModelException>(() =>
            GradingResponseValidator.Parse(Json(C("K1"), C("K1"), C("K2")), Keys)
        );
    }

    [Fact]
    public void Unknown_criterion_is_rejected()
    {
        Assert.Throws<ModelException>(() =>
            GradingResponseValidator.Parse(Json(C("K1"), C("K2"), C("K9")), Keys)
        );
    }

    [Fact]
    public void Invalid_level_is_rejected()
    {
        Assert.Throws<ModelException>(() =>
            GradingResponseValidator.Parse(Json(C("K1", "super"), C("K2")), Keys)
        );
    }

    [Fact]
    public void Broken_json_is_rejected()
    {
        Assert.Throws<ModelException>(() => GradingResponseValidator.Parse("{nope", Keys));
    }
}

public class SubmissionGradingServiceTests
{
    private sealed class FakeClaude : IModelGateway
    {
        public List<ModelJsonRequest> Requests { get; } = [];

        public Task<ModelJsonResponse> CompleteJsonAsync(
            ModelJsonRequest request,
            CancellationToken cancellationToken
        )
        {
            Requests.Add(request);
            if (request.Schema["properties"]!.AsObject().ContainsKey("level"))
            {
                var key = Regex
                    .Match(((TextPart)request.Content[^1]).Text, @"criterion (K\d+)")
                    .Groups[1]
                    .Value;
                var answer = JsonSerializer.Serialize(
                    new
                    {
                        criterionId = key,
                        level = "partly",
                        between = true,
                        justification = "j",
                        confidence = "low",
                    }
                );
                return Task.FromResult(
                    new ModelJsonResponse(answer, "claude-opus-5-5", new ModelUsage(1, 2, 3, 4))
                );
            }
            var text = string.Join(
                "\n",
                request.SharedContext.OfType<TextPart>().Select(p => p.Text)
            );
            var keys = Enumerable
                .Range(1, 20)
                .Select(i => $"K{i}")
                .Where(k => text.Contains($"- {k}:"))
                .ToList();
            var json = JsonSerializer.Serialize(
                new
                {
                    description = "x",
                    criteria = keys.Select(k => new
                    {
                        criterionId = k,
                        level = "met",
                        justification = "j",
                        confidence = "medium",
                    }),
                    overallComment = "o",
                    strengths = Array.Empty<string>(),
                    nextSteps = Array.Empty<string>(),
                }
            );
            return Task.FromResult(
                new ModelJsonResponse(json, "claude-opus-5-5", new ModelUsage(1, 2, 3, 4))
            );
        }
    }

    private static Exam ExampleExam()
    {
        var exam = new Exam
        {
            Title = "Stadt von oben",
            ExerciseText = "Zeichne eine Stadt von oben.",
        };
        var perspective = new RubricCategory { Name = "Perspektivisches Zeichnen", Order = 0 };
        perspective.Criteria.Add(
            new RubricCriterion { Text = "Perspektivisch korrekt.", Order = 0 }
        );
        perspective.Criteria.Add(new RubricCriterion { Text = "Realistisch.", Order = 1 });
        var process = new RubricCategory { Name = "Prozess und Engagement", Order = 1 };
        process.Criteria.Add(
            new RubricCriterion
            {
                Text = "Mit Ausdauer gearbeitet.",
                AssessedBy = AssessedBy.Teacher,
            }
        );
        exam.Categories.AddRange([perspective, process]);
        return exam;
    }

    private static byte[] Photo() =>
        ImagePreprocessorTests.Image(3000, 4000, SKEncodedImageFormat.Jpeg);

    [Fact]
    public async Task Teacher_only_criteria_are_not_sent_and_result_maps_back()
    {
        var claude = new FakeClaude();
        var exam = ExampleExam();

        var result = await new SubmissionGradingService(claude).GradeAsync(
            GradingContext.From(exam, null),
            [Photo()],
            TestContext.Current.CancellationToken
        );

        var rubric = string.Join(
            "\n",
            claude.Requests[0].SharedContext.OfType<TextPart>().Select(p => p.Text)
        );
        Assert.DoesNotContain("Ausdauer", rubric);
        Assert.Equal(2, result.Criteria.Count);
        Assert.Equal(
            exam.OrderedCriteria().Take(2).Select(c => c.Id),
            result.Criteria.Select(c => c.CriterionId)
        );
        Assert.Equal("claude-opus-5-5", result.Model);
    }

    [Fact]
    public async Task Without_ai_feedback_the_ai_is_asked_for_levels_only()
    {
        var claude = new FakeClaude();
        var exam = ExampleExam();
        var service = new SubmissionGradingService(claude);

        await service.GradeAsync(
            GradingContext.From(exam, null),
            [Photo()],
            TestContext.Current.CancellationToken
        );
        exam.WithoutAiFeedback = true;
        var result = await service.GradeAsync(
            GradingContext.From(exam, null),
            [Photo()],
            TestContext.Current.CancellationToken
        );

        Assert.Contains("overallComment", Properties(claude.Requests[0]));
        Assert.DoesNotContain("overallComment", Properties(claude.Requests[1]));
        Assert.DoesNotContain("strengths", Properties(claude.Requests[1]));
        Assert.DoesNotContain("nextSteps", Properties(claude.Requests[1]));
        Assert.Contains(
            "write no overall comment",
            ((TextPart)claude.Requests[1].Content[^1]).Text
        );
        Assert.Equal(2, result.Criteria.Count);
    }

    [Fact]
    public async Task One_criterion_is_assessed_alone_with_the_same_shared_context_as_a_whole_work()
    {
        var claude = new FakeClaude();
        var exam = ExampleExam();
        var second = exam.OrderedCriteria().ElementAt(1);
        var service = new SubmissionGradingService(claude);

        await service.GradeAsync(
            GradingContext.From(exam, null),
            [Photo()],
            TestContext.Current.CancellationToken
        );
        var result = await service.GradeCriterionAsync(
            GradingContext.From(exam, null),
            second.Id,
            [Photo()],
            TestContext.Current.CancellationToken
        );

        Assert.Equal(second.Id, result.Criterion.CriterionId);
        Assert.Equal(Level.PartlyMet, result.Criterion.Level);
        Assert.True(result.Criterion.Between);
        Assert.Equal(Confidence.Low, result.Criterion.Confidence);
        Assert.Equal("claude-opus-5-5", result.Model);
        Assert.Contains(
            "only against criterion K2",
            ((TextPart)claude.Requests[1].Content[^1]).Text
        );
        Assert.Equal(
            claude.Requests[0].SharedContext.Select(Describe),
            claude.Requests[1].SharedContext.Select(Describe)
        );
    }

    [Fact]
    public async Task A_teacher_only_criterion_is_not_assessed_by_the_ai()
    {
        var exam = ExampleExam();
        var teacherOnly = exam.OrderedCriteria().Single(c => c.AssessedBy == AssessedBy.Teacher);

        await Assert.ThrowsAsync<ModelException>(() =>
            new SubmissionGradingService(new FakeClaude()).GradeCriterionAsync(
                GradingContext.From(exam, null),
                teacherOnly.Id,
                [Photo()],
                TestContext.Current.CancellationToken
            )
        );
    }

    private static IEnumerable<string> Properties(ModelJsonRequest request) =>
        request.Schema["properties"]!.AsObject().Select(p => p.Key);

    [Fact]
    public async Task Student_name_is_never_sent_and_shared_prefix_is_identical_across_students()
    {
        var claude = new FakeClaude();
        var exam = ExampleExam();
        exam.Submissions.Add(new Submission { StudentName = "Lena Muster" });
        exam.Submissions.Add(new Submission { StudentName = "Noah Beispiel" });
        var service = new SubmissionGradingService(claude);

        foreach (var _ in exam.Submissions)
        {
            await service.GradeAsync(
                GradingContext.From(exam, null),
                [Photo(), Photo()],
                TestContext.Current.CancellationToken
            );
        }

        var all = claude
            .Requests.SelectMany(r => r.SharedContext.Concat(r.Content))
            .OfType<TextPart>()
            .Select(p => p.Text)
            .ToList();
        all.AddRange(claude.Requests.Select(r => r.SystemPrompt));
        Assert.DoesNotContain(all, t => t.Contains("Lena") || t.Contains("Noah"));

        var first = claude.Requests[0].SharedContext.Select(Describe);
        var second = claude.Requests[1].SharedContext.Select(Describe);
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task Names_in_image_metadata_are_not_sent()
    {
        var claude = new FakeClaude();
        var photo = WithMetadata(Photo(), "Lena Muster");
        Assert.True(Contains(photo, "Lena Muster"));

        await new SubmissionGradingService(claude).GradeAsync(
            GradingContext.From(ExampleExam(), null),
            [photo],
            TestContext.Current.CancellationToken
        );

        var sent = claude.Requests[0].Content.OfType<ImagePart>().Single().Jpeg;
        Assert.False(Contains(sent, "Lena Muster"));
    }

    private static byte[] WithMetadata(byte[] jpeg, string text)
    {
        var payload = System.Text.Encoding.ASCII.GetBytes(text);
        byte[] exif = [.. "Exif\0\0"u8, .. payload];
        return [.. jpeg[..2], .. Segment(0xE1, exif), .. Segment(0xFE, payload), .. jpeg[2..]];

        static byte[] Segment(byte marker, byte[] data) =>
            [
                0xFF,
                marker,
                (byte)((data.Length + 2) >> 8),
                (byte)((data.Length + 2) & 0xFF),
                .. data,
            ];
    }

    private static bool Contains(byte[] haystack, string text) =>
        haystack.AsSpan().IndexOf(System.Text.Encoding.ASCII.GetBytes(text)) >= 0;

    [Fact]
    public async Task Images_are_downscaled_and_labelled()
    {
        var claude = new FakeClaude();

        await new SubmissionGradingService(claude).GradeAsync(
            GradingContext.From(ExampleExam(), null),
            [Photo(), Photo()],
            TestContext.Current.CancellationToken
        );

        var content = claude.Requests[0].Content;
        Assert.Equal("Image 1 of 2:", ((TextPart)content[0]).Text);
        using var codec = SKCodec.Create(new MemoryStream(((ImagePart)content[1]).Jpeg));
        Assert.Equal(1568, Math.Max(codec.Info.Width, codec.Info.Height));
        Assert.Equal(2, content.OfType<ImagePart>().Count());
    }

    private static string Describe(ContentPart part) =>
        part switch
        {
            TextPart t => "T:" + t.Text,
            ImagePart i => "I:" + i.Jpeg.Length,
            _ => part.GetType().Name,
        };
}

public class RubricImportParseTests
{
    [Fact]
    public void Categories_and_criteria_keep_order_and_assessor()
    {
        const string json = """
            {"categories":[
              {"name":"Perspektivisches Zeichnen","criteria":[{"text":"A","assessedBy":"ai"},{"text":"B","assessedBy":"ai"}]},
              {"name":"Leer","criteria":[]},
              {"name":"Prozess und Engagement","criteria":[{"text":"Ausdauer","assessedBy":"teacher"}]}
            ]}
            """;

        var categories = RubricImportService.Parse(json);

        Assert.Equal(
            ["Perspektivisches Zeichnen", "Prozess und Engagement"],
            categories.Select(c => c.Name)
        );
        Assert.Equal([0, 1], categories.Select(c => c.Order));
        Assert.Equal(AssessedBy.Teacher, categories[1].Criteria[0].AssessedBy);
        Assert.Equal(["A", "B"], categories[0].Criteria.Select(c => c.Text));
    }

    [Fact]
    public void Empty_rubric_is_rejected()
    {
        Assert.Throws<ModelException>(() => RubricImportService.Parse("""{"categories":[]}"""));
    }
}
