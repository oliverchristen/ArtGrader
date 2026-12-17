using System.Text;
using System.Text.RegularExpressions;
using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;
using ArtGrader.Web.Export;
using ArtGrader.Web.Services;
using ClosedXML.Excel;

namespace ArtGrader.Web.Tests;

public partial class ExportTests
{
    private static Exam ExampleExam()
    {
        var exam = new Exam
        {
            Title = "Stadt von oben",
            SchoolClass = "2b",
            Settings = new GradingSettings
            {
                PointsExceeded = 3,
                PointsMet = 2,
                PointsPartlyMet = 1,
                PointsNotMet = 0,
                RoundingStep = 0.5m,
            },
        };
        var perspective = new RubricCategory { Name = "Perspektivisches Zeichnen", Order = 0 };
        perspective.Criteria.Add(
            new RubricCriterion { Text = "Die Zeichnung ist perspektivisch korrekt.", Order = 0 }
        );
        perspective.Criteria.Add(
            new RubricCriterion { Text = "Die Standflächen der Häuser sind sinnvoll.", Order = 1 }
        );
        var process = new RubricCategory { Name = "Prozess und Engagement", Order = 1 };
        process.Criteria.Add(
            new RubricCriterion
            {
                Text = "Mit Ausdauer gearbeitet.",
                AssessedBy = AssessedBy.Teacher,
            }
        );
        exam.Categories.AddRange([perspective, process]);

        var complete = new Submission
        {
            StudentName = "Zoë Müller",
            TeacherComment =
                "Sehr «räumlich» – toll gemacht! Nächstes Mal: Dächer “detailreicher”, z. B. Pools…",
        };
        var criteria = exam.OrderedCriteria().ToList();
        var first = complete.AssessmentFor(criteria[0].Id);
        first.AiLevel = Level.Met;
        first.AiJustification =
            "Die Fluchtlinien laufen sauber zum Fluchtpunkt; nur unten rechts weichen sie ab.";
        complete.AssessmentFor(criteria[1].Id).AiLevel = Level.Exceeded;
        complete.AssessmentFor(criteria[2].Id).TeacherLevel = Level.Met;

        var open = new Submission { StudentName = "Noah" };
        open.AssessmentFor(criteria[0].Id).AiLevel = Level.PartlyMet;
        exam.Submissions.AddRange([complete, open]);
        return exam;
    }

    [Fact]
    public void Pdf_renders_german_typography_with_the_bundled_font()
    {
        var pdf = FeedbackPdf.Create(
            ExampleExam(),
            ExampleExam().Submissions,
            includeJustifications: true
        );

        Assert.True(pdf.Length > 1000);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(pdf, 0, 4));
    }

    [Fact]
    public void Pdf_states_that_ai_helped_and_which_model_it_was_but_never_whether_the_teacher_has_completed_it()
    {
        var done = new Submission
        {
            ModelId = "claude-opus-5-5",
            ModelProvider = AiProvider.Anthropic,
            Status = SubmissionStatus.Completed,
        };
        var open = new Submission
        {
            ModelId = "qwen3.8:27b",
            ModelProvider = AiProvider.Ollama,
            Status = SubmissionStatus.Suggested,
        };

        Assert.Equal(
            "Die Einschätzung wurde mit Unterstützung einer KI vorbereitet (Claude, Modell claude-opus-5-5). Die Lehrperson entscheidet über die Stufen und die Note.",
            FeedbackPdf.AiNoticeFor(done)
        );
        Assert.Equal(
            "Die Einschätzung wurde mit Unterstützung einer KI vorbereitet (lokales Modell qwen3.8:27b). Die Lehrperson entscheidet über die Stufen und die Note.",
            FeedbackPdf.AiNoticeFor(open)
        );
        Assert.Null(
            FeedbackPdf.AiNoticeFor(new Submission { Status = SubmissionStatus.Completed })
        );
    }

    [Fact]
    public void Pdf_shows_the_points_only_when_the_teacher_wants_them()
    {
        var exam = ExampleExam();
        var work = exam.Submissions[0];

        Assert.Equal("7 von 9 Punkten", FeedbackPdf.PointsLine(exam, work, includePoints: true));
        Assert.Null(FeedbackPdf.PointsLine(exam, work, includePoints: false));
    }

    [Fact]
    public void Pdf_explains_the_ai_marks_only_together_with_the_ai_justifications()
    {
        var exam = ExampleExam();
        var work = exam.Submissions[0];

        Assert.True(FeedbackPdf.ShowsAiLegend(exam, work, includeJustifications: true));
        Assert.False(FeedbackPdf.ShowsAiLegend(exam, work, includeJustifications: false));
    }

    [Fact]
    public void Pdf_leaves_out_the_ai_feedback_when_the_ai_may_not_write_feedback()
    {
        var exam = ExampleExam();
        var noah = exam.Submissions[1];
        noah.Assessments.Single().SetTeacherLevel(Level.Met);
        noah.AiOverallComment = "Die Häuser wirken plastisch.";

        Assert.True(FeedbackPdf.ShowsAiLegend(exam, noah, includeJustifications: true));
        Assert.Equal((noah.AiOverallComment, true), FeedbackPdf.FeedbackFor(exam, noah));

        exam.WithoutAiFeedback = true;

        Assert.False(FeedbackPdf.ShowsAiLegend(exam, noah, includeJustifications: true));
        Assert.Null(FeedbackPdf.FeedbackFor(exam, noah));
        var zoe = exam.Submissions[0];
        Assert.Equal((zoe.TeacherComment, false), FeedbackPdf.FeedbackFor(exam, zoe));
    }

    [Fact]
    public void Excel_does_not_say_whether_a_work_is_completed()
    {
        var exam = ExampleExam();
        exam.Submissions[0].Status = SubmissionStatus.Completed;

        using var workbook = new XLWorkbook(new MemoryStream(ExcelExporter.Create(exam)));
        var sheet = workbook.Worksheet("Noten");

        Assert.DoesNotContain(sheet.CellsUsed(), c =>
            c.GetString() is "Status"
            || c.GetString() == LevelText.Label(SubmissionStatus.Completed)
        );
    }

    [Fact]
    public void Pdf_takes_the_colours_of_the_chosen_theme()
    {
        var atelier = PdfColors.For(AppTheme.Atelier);
        var marker = PdfColors.For(AppTheme.Marker);

        Assert.Equal("#1f4fe0", atelier.Ai);
        Assert.Equal("#6b3fa0", marker.Ai);
        Assert.Equal("#f2a487", marker.Level1);
        var pdf = FeedbackPdf.Create(
            ExampleExam(),
            ExampleExam().Submissions,
            includeJustifications: true,
            colors: marker
        );
        Assert.Equal("%PDF", Encoding.ASCII.GetString(pdf, 0, 4));
    }

    [Fact]
    public void The_riso_theme_prints_its_blue_and_pink_on_the_sheets_and_pages()
    {
        var pdf = PdfColors.For(AppTheme.Riso);
        var page = PageColors.For(AppTheme.Riso);

        Assert.Equal("#0078bf", pdf.Ai);
        Assert.Equal("#ff48b0", page.First);
        Assert.Contains(Themes.All, t => t.Theme == AppTheme.Riso);
    }

    [Fact]
    public void Excel_lists_every_student_with_grade_and_open_grade_as_blank()
    {
        var exam = ExampleExam();

        using var workbook = new XLWorkbook(new MemoryStream(ExcelExporter.Create(exam)));
        var sheet = workbook.Worksheet("Noten");

        Assert.Equal("Name", sheet.Cell(4, 1).GetString());
        Assert.Equal("K3", sheet.Cell(4, 4).GetString());
        var rows = Enumerable
            .Range(5, 2)
            .ToDictionary(r => sheet.Cell(r, 1).GetString(), sheet.Row);
        Assert.Equal(5.0, rows["Zoë Müller"].Cell(6).GetDouble());
        Assert.True(rows["Noah"].Cell(6).IsEmpty());
        Assert.Equal(3, workbook.Worksheet("Kriterien").RowsUsed().Count() - 1);
    }

    [Fact]
    public void Excel_shows_levels_with_their_sign_and_the_self_assessment_beside_the_grade()
    {
        var exam = ExampleExam();
        var noah = exam.Submissions[1];
        noah.AssessmentFor(exam.OrderedCriteria().First().Id)
            .SetTeacherLevel(Level.Met, between: true);
        noah.SelfAssessment = 4.5m;

        using var workbook = new XLWorkbook(new MemoryStream(ExcelExporter.Create(exam)));
        var sheet = workbook.Worksheet("Noten");

        Assert.Equal("Selbsteinschätzung", sheet.Cell(4, 7).GetString());
        Assert.Equal("++/+", sheet.Cell(6, 2).GetString());
        Assert.Equal(XLFillPatternValues.LightUp, sheet.Cell(6, 2).Style.Fill.PatternType);
        Assert.Equal("++", sheet.Cell(5, 3).GetString());
        Assert.Equal(4.5, sheet.Cell(6, 7).GetDouble());
        Assert.True(sheet.Cell(5, 7).IsEmpty());
        // The self-assessment never counts: Noah's grade stays open.
        Assert.True(sheet.Cell(6, 6).IsEmpty());
    }

    [Fact]
    public void Pdf_shows_a_level_between_two_levels_and_the_self_assessment()
    {
        var exam = ExampleExam();
        var zoe = exam.Submissions[0];
        zoe.AssessmentFor(exam.OrderedCriteria().First().Id)
            .SetTeacherLevel(Level.PartlyMet, between: true);
        zoe.SelfAssessment = 5m;
        var noah = exam.Submissions[1].AssessmentFor(exam.OrderedCriteria().First().Id);
        noah.AiBetween = true;

        var pdf = FeedbackPdf.Create(exam, exam.Submissions, includeJustifications: true);

        Assert.Equal("%PDF", Encoding.ASCII.GetString(pdf, 0, 4));
        Assert.Equal("5.0", FeedbackPdf.SelfAssessmentGrade(zoe));
        Assert.Null(FeedbackPdf.SelfAssessmentGrade(exam.Submissions[1]));
    }

    [Fact]
    public void Self_assessment_sheets_come_blank_or_one_per_work()
    {
        var exam = ExampleExam();

        var blank = FeedbackPdf.CreateBlank(exam);
        var perWork = FeedbackPdf.CreateBlank(exam, exam.Submissions);

        Assert.Equal("%PDF", Encoding.ASCII.GetString(blank, 0, 4));
        Assert.Equal("%PDF", Encoding.ASCII.GetString(perWork, 0, 4));
        Assert.Equal(1, PageCount(blank));
        Assert.Equal(2, PageCount(perWork));
    }

    [Fact]
    public void Pdf_carries_only_the_glyphs_it_uses_and_stays_small()
    {
        var pdf = FeedbackPdf.CreateBlank(ExampleExam());

        // The four Lato files together have 2.7 MB; embedded whole, one sheet had more than 1 MB.
        Assert.InRange(pdf.Length, 1000, 150_000);
    }

    [Fact]
    public void A_long_rubric_goes_on_on_a_second_page()
    {
        var exam = ExampleExam();
        var longList = new RubricCategory { Name = "Lange Liste", Order = 2 };
        for (var i = 0; i < 40; i++)
        {
            longList.Criteria.Add(
                new RubricCriterion
                {
                    Text =
                        $"Kriterium {i} mit einem Text, der eine ganze Zeile füllt und darum umbricht.",
                    Order = i,
                }
            );
        }
        exam.Categories.Add(longList);

        var pdf = FeedbackPdf.Create(exam, exam.Submissions.Take(1), includeJustifications: true);

        Assert.Equal(2, PageCount(pdf));
    }

    private static int PageCount(byte[] pdf) => Page().Count(Encoding.Latin1.GetString(pdf));

    [GeneratedRegex(@"/Type\s*/Page[^s]")]
    private static partial Regex Page();
}
