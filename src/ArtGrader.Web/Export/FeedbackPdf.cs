using ArtGrader.Core.Domain;
using ArtGrader.Core.Ai;
using ArtGrader.Core.Grading;
using ArtGrader.Core.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.Export;

public static class FeedbackPdf
{
    private const float PhotoColumnWidth = 160;

    /// <summary>Declares the AI use and names the model; null if no AI assessed the work.</summary>
    public static string? AiNoticeFor(Submission submission) =>
        ModelNames.Describe(submission) is not { } model ? null
        : submission.Status == SubmissionStatus.Abgeschlossen
            ? T("This assessment was prepared with AI support ({0}). The teacher checked every criterion and set the grade.", model)
            : T("Draft: this assessment was prepared with AI support ({0}). The teacher has not completed it yet.", model);

    /// <summary>The line «13 of 18 points» below the name, or null when the teacher leaves the points out.</summary>
    public static string? PointsLine(Exam exam, Submission submission, bool includePoints) =>
        includePoints && GradeCalculator.Calculate(exam, submission) is var result
            ? T("{0:0.##} of {1:0.##} points", result.Points, result.MaxPoints)
            : null;

    /// <summary>The line «Self-assessment: 4.5», or null when the student has not given themselves a grade.</summary>
    public static string? SelfAssessmentLine(Submission submission) =>
        submission.SelfAssessment is { } self ? T("Self-assessment: {0:0.0#}", self) : null;

    public static byte[] Create(
        Exam exam,
        IEnumerable<Submission> submissions,
        bool includeJustifications,
        IReadOnlyDictionary<Guid, byte[]>? images = null,
        bool includePoints = true,
        PdfColors? colors = null) =>
        Build(exam, submissions, includeJustifications, images, includePoints, colors).GeneratePdf();

    public static IDocument Build(
        Exam exam,
        IEnumerable<Submission> submissions,
        bool includeJustifications,
        IReadOnlyDictionary<Guid, byte[]>? images = null,
        bool includePoints = true,
        PdfColors? colors = null) =>
        Document.Create(container =>
        {
            foreach (var submission in submissions)
            {
                container.Page(page => ComposePage(page, exam, submission, includeJustifications, images, includePoints, colors ?? PdfColors.Atelier, blank: false));
            }
        });

    /// <summary>
    /// The assessment sheet without levels, grade and feedback, for the students to assess themselves. Without works one
    /// sheet with an empty name line, to copy for the class; with works one sheet per work with its name and photo.
    /// </summary>
    public static byte[] CreateBlank(
        Exam exam,
        IEnumerable<Submission>? submissions = null,
        IReadOnlyDictionary<Guid, byte[]>? images = null,
        PdfColors? colors = null) =>
        BuildBlank(exam, submissions, images, colors).GeneratePdf();

    public static IDocument BuildBlank(
        Exam exam,
        IEnumerable<Submission>? submissions = null,
        IReadOnlyDictionary<Guid, byte[]>? images = null,
        PdfColors? colors = null) =>
        Document.Create(container =>
        {
            foreach (var submission in submissions?.ToList() is { Count: > 0 } works ? works : [new Submission()])
            {
                container.Page(page => ComposePage(page, exam, submission, false, images, false, colors ?? PdfColors.Atelier, blank: true));
            }
        });

    private static void ComposePage(
        PageDescriptor page,
        Exam exam,
        Submission submission,
        bool includeJustifications,
        IReadOnlyDictionary<Guid, byte[]>? images,
        bool includePoints,
        PdfColors c,
        bool blank)
    {
        page.Size(PageSizes.A4);
        page.Margin(1.2f, Unit.Centimetre);
        page.DefaultTextStyle(t => t.FontSize(9f).FontColor(c.Ink));

        page.Header().PaddingBottom(10).BorderBottom(1).BorderColor(c.Line).Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text(blank ? T("SELF-ASSESSMENT") : T("ASSESSMENT")).FontSize(7.5f).Bold().LetterSpacing(0.15f).FontColor(c.Accent);
                column.Item().Text(exam.Title).FontSize(17).Bold();
            });
            row.AutoItem().AlignBottom().AlignRight().Text(t =>
            {
                t.DefaultTextStyle(s => s.FontColor(c.InkSoft));
                if (!string.IsNullOrWhiteSpace(exam.SchoolClass))
                {
                    t.Span(T("Class {0}  ·  ", exam.SchoolClass));
                }
                t.Span(exam.Date.ToString(T("dd/MM/yyyy"), Language.Culture));
            });
        });

        page.Content().PaddingTop(12).Column(column =>
        {
            column.Spacing(12);
            column.Item().Row(row =>
            {
                var photos = submission.Images
                    .OrderBy(i => i.Order)
                    .Select(i => images is not null && images.TryGetValue(i.Id, out var bytes) ? bytes : null)
                    .OfType<byte[]>()
                    .ToList();
                if (photos.Count > 0)
                {
                    row.ConstantItem(PhotoColumnWidth).Column(photoColumn => ComposePhotos(photoColumn, photos, c));
                    row.ConstantItem(16);
                }
                row.RelativeItem().Column(summary =>
                {
                    if (blank)
                    {
                        ComposeBlankSummary(summary, submission, c);
                    }
                    else
                    {
                        ComposeSummary(summary, exam, submission, includePoints, c);
                    }
                });
            });

            column.Item().Element(container => ComposeTable(container, exam, blank ? new Submission() : submission, includeJustifications && !blank, c));

            if (blank)
            {
                column.Item().Column(own =>
                {
                    own.Item().Text(T("My comment")).Bold().FontSize(9.5f);
                    own.Item().PaddingTop(4).Height(90).Border(0.75f).BorderColor(c.Line).CornerRadius(6);
                });
            }
            else if (ShowsAiLegend(submission, includeJustifications))
            {
                column.Item().Row(legend =>
                {
                    legend.AutoItem().AlignMiddle().Element(x => AiBadge(x, c));
                    legend.ConstantItem(5);
                    legend.RelativeItem().AlignMiddle()
                        .Text(T("Suggested by the AI: texts marked like this and levels with a blue ring."))
                        .FontSize(7.5f).FontColor(c.AiInk);
                });
            }
        });

        page.Footer().Column(footer =>
        {
            if (!blank && AiNoticeFor(submission) is { } notice)
            {
                footer.Item().PaddingBottom(4).AlignCenter().Text(notice).FontSize(7.5f).FontColor(c.InkSoft);
            }
            footer.Item().AlignCenter().Text(T("Visual Arts")).FontSize(7).FontColor(c.InkSoft);
        });
    }

    private static void ComposePhotos(ColumnDescriptor column, IReadOnlyList<byte[]> photos, PdfColors c)
    {
        column.Spacing(6);
        column.Item().Background("#ffffff").Border(0.5f).BorderColor(c.Line).Padding(4)
            .MaxHeight(210).Image(photos[0]).FitArea();
        if (photos.Count > 1)
        {
            column.Item().Row(row =>
            {
                row.Spacing(4);
                foreach (var photo in photos.Skip(1).Take(3))
                {
                    row.RelativeItem().Border(0.5f).BorderColor(c.Line).Padding(2).Height(48).Image(photo).FitArea();
                }
                for (var i = photos.Count - 1; i < 3; i++)
                {
                    row.RelativeItem();
                }
            });
        }
    }

    private static void ComposeSummary(ColumnDescriptor column, Exam exam, Submission submission, bool includePoints, PdfColors c)
    {
        var grade = GradeCalculator.FinalGrade(exam, submission);

        column.Spacing(8);
        column.Item().Row(row =>
        {
            row.RelativeItem().Column(name =>
            {
                name.Item().Text(T("Name")).FontSize(7.5f).FontColor(c.InkSoft);
                name.Item().Text(submission.StudentName).FontSize(16).Bold().Italic();
                if (PointsLine(exam, submission, includePoints) is { } points)
                {
                    name.Item().PaddingTop(4).Text(points).FontColor(c.InkSoft);
                }
                if (SelfAssessmentLine(submission) is { } self)
                {
                    name.Item().PaddingTop(2).Text(self).FontColor(c.InkSoft);
                }
            });
            row.ConstantItem(78).Height(78).Border(2.5f).BorderColor(c.Grade).CornerRadius(39)
                .AlignCenter().AlignMiddle().Column(stamp =>
                {
                    stamp.Item().AlignCenter().Text(grade is null ? "–" : grade.Value.ToString("0.0#"))
                        .FontSize(26).Bold().FontColor(c.Grade);
                    stamp.Item().AlignCenter().Text(T("GRADE")).FontSize(6.5f).Bold().LetterSpacing(0.15f).FontColor(c.Grade);
                });
        });

        var fromAi = string.IsNullOrWhiteSpace(submission.TeacherComment);
        var comment = fromAi ? submission.AiOverallComment : submission.TeacherComment;
        if (!string.IsNullOrWhiteSpace(comment))
        {
            column.Item().Background(fromAi ? c.AiWash : c.Paper).CornerRadius(6).Padding(10).Column(feedback =>
            {
                feedback.Item().Row(head =>
                {
                    if (fromAi)
                    {
                        head.AutoItem().AlignMiddle().Element(x => AiBadge(x, c));
                        head.ConstantItem(5);
                    }
                    head.AutoItem().AlignMiddle().Text(T("Feedback")).Bold().FontSize(9.5f).FontColor(fromAi ? c.Ai : c.Ink);
                });
                feedback.Item().PaddingTop(3).Text(comment).LineHeight(1.35f).FontColor(fromAi ? c.AiInk : c.Ink);
            });
        }
    }

    /// <summary>For the self-assessment: the name (or a line to write it on) and an empty circle for the own grade.</summary>
    private static void ComposeBlankSummary(ColumnDescriptor column, Submission submission, PdfColors c)
    {
        column.Item().Row(row =>
        {
            row.RelativeItem().Column(name =>
            {
                name.Item().Text(T("Name")).FontSize(7.5f).FontColor(c.InkSoft);
                if (string.IsNullOrWhiteSpace(submission.StudentName))
                {
                    name.Item().PaddingTop(22).PaddingRight(20).BorderBottom(0.75f).BorderColor(c.InkSoft);
                }
                else
                {
                    name.Item().Text(submission.StudentName).FontSize(16).Bold().Italic();
                }
            });
            row.ConstantItem(78).Height(78).Border(2.5f).BorderColor(c.Grade).CornerRadius(39)
                .AlignCenter().AlignBottom().PaddingBottom(12)
                .Text(T("MY GRADE")).FontSize(6.5f).Bold().LetterSpacing(0.15f).FontColor(c.Grade);
        });
    }

    private static void ComposeTable(IContainer container, Exam exam, Submission submission, bool includeJustifications, PdfColors c)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(6);
                foreach (var _ in LevelText.AllDescending)
                {
                    columns.RelativeColumn(1.1f);
                }
            });

            table.Header(header =>
            {
                header.Cell().Element(x => HeaderCell(x, c)).AlignBottom().Text(T("Criterion")).Bold();
                foreach (var level in LevelText.AllDescending)
                {
                    header.Cell().Element(x => LevelSeparator(x, level, c)).Element(x => HeaderCell(x, c)).Column(cell =>
                    {
                        cell.Item().AlignCenter().Width(22).Height(4).Background(c.LevelColor(level)).CornerRadius(2);
                        cell.Item().PaddingTop(3).AlignCenter().Text(LevelText.Label(level)).FontSize(7.5f).Bold();
                        cell.Item().AlignCenter().Text(LevelText.Short(level)).FontSize(6.5f).FontColor(c.InkSoft);
                    });
                }
            });

            foreach (var category in exam.Categories.OrderBy(c => c.Order))
            {
                table.Cell().PaddingTop(6).PaddingBottom(3).PaddingHorizontal(4)
                    .Text(category.Name).Bold().Italic().FontSize(10).FontColor(c.Accent);
                foreach (var level in LevelText.AllDescending)
                {
                    table.Cell().Element(x => LevelSeparator(x, level, c));
                }
                foreach (var criterion in category.Criteria.OrderBy(k => k.Order))
                {
                    var assessment = submission.Assessments.FirstOrDefault(a => a.CriterionId == criterion.Id);
                    table.Cell().Element(x => BodyCell(x, c)).Column(cell =>
                    {
                        cell.Item().Text(criterion.Text);
                        if (includeJustifications
                            && assessment is { AiJustification.Length: > 0 }
                            && KeepsAiLevel(assessment))
                        {
                            cell.Item().PaddingTop(2).Row(justification =>
                            {
                                justification.AutoItem().PaddingTop(1).Element(x => AiBadge(x, c));
                                justification.ConstantItem(4);
                                justification.RelativeItem().Text(assessment.AiJustification).FontSize(7.5f).Italic().FontColor(c.AiInk);
                            });
                        }
                    });
                    var between = assessment?.EffectiveBetween ?? false;
                    foreach (var level in LevelText.AllDescending)
                    {
                        var chosen = assessment?.EffectiveLevel == level;
                        if (between && chosen)
                        {
                            // Already drawn with the higher level, across both columns.
                            continue;
                        }
                        if (between && assessment!.EffectiveLevel + 1 == level)
                        {
                            // Between two levels: one cell over both columns, with the mark on the line between them.
                            // The mark is the same circle as for a whole level, its left half in the colour of the
                            // higher level and its right half in the colour of the lower level.
                            var lower = assessment.EffectiveLevel!.Value;
                            table.Cell().ColumnSpan(2).Element(x => LevelSeparator(x, level, c)).BorderBottom(0.5f).BorderColor(c.Line)
                                .Layers(layers =>
                                {
                                    layers.Layer().Row(columns =>
                                    {
                                        columns.RelativeItem().BorderRight(0.5f).BorderColor(c.Line);
                                        columns.RelativeItem();
                                    });
                                    layers.PrimaryLayer().PaddingVertical(4).AlignCenter().AlignMiddle()
                                        .Element(x => Mark(x, level, lower, FromAi(assessment), c));
                                });
                            continue;
                        }
                        var cell = table.Cell().Element(x => LevelSeparator(x, level, c)).Element(x => BodyCell(x, c)).AlignCenter().AlignMiddle();
                        if (chosen)
                        {
                            cell.Element(x => Mark(x, level, level, FromAi(assessment!), c));
                        }
                    }
                }
            }
        });
    }

    /// <summary>
    /// The cross on a level: a circle in the colour of the level. Between two levels its left half has the colour of
    /// the higher level and its right half the colour of the lower one. When the teacher kept the AI's level, a blue
    /// ring goes around the mark, like the dashed blue border in the app.
    /// </summary>
    private static void Mark(IContainer container, Level upper, Level lower, bool fromAi, PdfColors c)
    {
        const float size = 18;
        var ink = upper == lower ? c.MarkInk(upper) : c.Ink;
        if (fromAi)
        {
            container = container.Width(size + 6).Height(size + 6).Border(1.5f).BorderColor(c.Ai).CornerRadius((size + 6) / 2).Padding(2)
                .AlignCenter().AlignMiddle();
        }
        container.Width(size).Height(size).Layers(layers =>
        {
            layers.Layer().Background(c.LevelColor(lower)).CornerRadius(size / 2);
            if (upper != lower)
            {
                layers.Layer().Row(halves =>
                {
                    halves.RelativeItem().Background(c.LevelColor(upper)).CornerRadiusTopLeft(size / 2).CornerRadiusBottomLeft(size / 2);
                    halves.RelativeItem();
                });
            }
            layers.PrimaryLayer().AlignCenter().AlignMiddle().Text("X").FontSize(9).Bold().FontColor(ink);
        });
    }

    /// <summary>A thin vertical line between two level columns; none on the left of the first level.</summary>
    private static IContainer LevelSeparator(IContainer container, Level level, PdfColors c) =>
        level == LevelText.AllDescending.First() ? container : container.BorderLeft(0.5f).BorderColor(c.Line);

    /// <summary>The small blue «KI» / «AI» tag that marks what the AI wrote or suggested.</summary>
    private static void AiBadge(IContainer container, PdfColors c) =>
        container.Background(c.Ai).CornerRadius(3).PaddingHorizontal(3).PaddingVertical(0.5f)
            .Text(T("AI")).FontSize(6).Bold().LetterSpacing(0.05f).FontColor("#ffffff");

    /// <summary>The level comes from the AI and the teacher did not change it.</summary>
    private static bool FromAi(CriterionAssessment assessment) => assessment.TeacherLevel is null && assessment.AiLevel is not null;

    /// <summary>The level is still the AI's, so its justification still fits.</summary>
    private static bool KeepsAiLevel(CriterionAssessment assessment) =>
        assessment.TeacherLevel is null || assessment.AiSuggests(assessment.TeacherLevel.Value, assessment.EffectiveBetween);

    /// <summary>
    /// The line that explains the AI marks. Only with the AI's justifications: without them the teacher wants a sheet
    /// without AI details; the notice in the footer still says that AI helped.
    /// </summary>
    public static bool ShowsAiLegend(Submission submission, bool includeJustifications) =>
        includeJustifications && HasAiContent(submission, includeJustifications);

    private static bool HasAiContent(Submission submission, bool includeJustifications) =>
        submission.Assessments.Any(FromAi)
        || (string.IsNullOrWhiteSpace(submission.TeacherComment) && !string.IsNullOrWhiteSpace(submission.AiOverallComment))
        || (includeJustifications && submission.Assessments.Any(a => a.AiJustification.Length > 0 && KeepsAiLevel(a)));

    private static IContainer HeaderCell(IContainer container, PdfColors c) =>
        container.BorderBottom(1).BorderColor(c.Ink).PaddingVertical(4).PaddingHorizontal(4);

    private static IContainer BodyCell(IContainer container, PdfColors c) =>
        container.BorderBottom(0.5f).BorderColor(c.Line).PaddingVertical(4).PaddingHorizontal(4);
}
