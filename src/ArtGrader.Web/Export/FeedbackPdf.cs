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
                container.Page(page => ComposePage(page, exam, submission, includeJustifications, images, includePoints, colors ?? PdfColors.Atelier));
            }
        });

    private static void ComposePage(
        PageDescriptor page,
        Exam exam,
        Submission submission,
        bool includeJustifications,
        IReadOnlyDictionary<Guid, byte[]>? images,
        bool includePoints,
        PdfColors c)
    {
        page.Size(PageSizes.A4);
        page.Margin(1.2f, Unit.Centimetre);
        page.DefaultTextStyle(t => t.FontSize(9f).FontColor(c.Ink));

        page.Header().PaddingBottom(10).BorderBottom(1).BorderColor(c.Line).Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text(T("ASSESSMENT")).FontSize(7.5f).Bold().LetterSpacing(0.15f).FontColor(c.Accent);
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
                row.RelativeItem().Column(summary => ComposeSummary(summary, exam, submission, includePoints, c));
            });

            column.Item().Element(container => ComposeTable(container, exam, submission, includeJustifications, c));

            if (ShowsAiLegend(submission, includeJustifications))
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
            if (AiNoticeFor(submission) is { } notice)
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
                    header.Cell().Element(x => HeaderCell(x, c)).Column(cell =>
                    {
                        cell.Item().AlignCenter().Width(22).Height(4).Background(c.LevelColor(level)).CornerRadius(2);
                        cell.Item().PaddingTop(3).AlignCenter().Text(LevelText.Label(level)).FontSize(7.5f).Bold();
                        cell.Item().AlignCenter().Text(LevelText.Short(level)).FontSize(6.5f).FontColor(c.InkSoft);
                    });
                }
            });

            foreach (var category in exam.Categories.OrderBy(c => c.Order))
            {
                table.Cell().ColumnSpan(5).PaddingTop(6).PaddingBottom(3).PaddingHorizontal(4)
                    .Text(category.Name).Bold().Italic().FontSize(10).FontColor(c.Accent);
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
                        var cell = table.Cell().Element(x => BodyCell(x, c)).AlignCenter().AlignMiddle();
                        if (between)
                        {
                            // Between two levels: a smaller mark in both columns, as a teacher ticks the line between them on paper.
                            if (chosen || assessment!.EffectiveLevel + 1 == level)
                            {
                                cell.Width(14).Height(14).Background(c.LevelColor(level)).CornerRadius(7)
                                    .AlignCenter().AlignMiddle().Text("X").FontSize(7).Bold().FontColor(c.MarkInk(level));
                            }
                        }
                        else if (chosen && FromAi(assessment!))
                        {
                            // The teacher kept the AI's level: a blue ring around the mark, like the dashed blue border in the app.
                            cell.Width(24).Height(24).Border(1.5f).BorderColor(c.Ai).CornerRadius(12).Padding(2)
                                .Background(c.LevelColor(level)).CornerRadius(10)
                                .AlignCenter().AlignMiddle().Text("X").FontSize(9).Bold().FontColor(c.MarkInk(level));
                        }
                        else if (chosen)
                        {
                            cell.Width(18).Height(18).Background(c.LevelColor(level)).CornerRadius(9)
                                .AlignCenter().AlignMiddle().Text("X").FontSize(9).Bold().FontColor(c.MarkInk(level));
                        }
                    }
                }
            }
        });
    }

    /// <summary>The small blue «KI» / «AI» tag that marks what the AI wrote or suggested.</summary>
    private static void AiBadge(IContainer container, PdfColors c) =>
        container.Background(c.Ai).CornerRadius(3).PaddingHorizontal(3).PaddingVertical(0.5f)
            .Text(T("AI")).FontSize(6).Bold().LetterSpacing(0.05f).FontColor("#ffffff");

    /// <summary>The level comes from the AI and the teacher did not change it.</summary>
    private static bool FromAi(CriterionAssessment assessment) => assessment.TeacherLevel is null && assessment.AiLevel is not null;

    /// <summary>The level is still the AI's, so its justification still fits.</summary>
    private static bool KeepsAiLevel(CriterionAssessment assessment) =>
        assessment.TeacherLevel is null || (assessment.TeacherLevel == assessment.AiLevel && !assessment.EffectiveBetween);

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
