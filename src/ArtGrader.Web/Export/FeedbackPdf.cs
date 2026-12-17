using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Grading;
using ArtGrader.Core.Localization;
using ArtGrader.Web.Export.Pdf;
using SkiaSharp;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.Export;

public static class FeedbackPdf
{
    private const float PhotoColumnWidth = 160;

    /// <summary>The page margin: 1.2 cm.</summary>
    private const float Margin = 1.2f * 72 / 2.54f;

    /// <summary>
    /// Declares the AI use and names the model; null if no AI assessed the work. It never says whether the teacher has
    /// completed the assessment: the sheet is for the student.
    /// </summary>
    public static string? AiNoticeFor(Submission submission) =>
        ModelNames.Describe(submission) is not { } model
            ? null
            : T(
                "This assessment was prepared with AI support ({0}). The teacher decides on the levels and the grade.",
                model
            );

    /// <summary>
    /// The feedback on the sheet: the teacher's; while that is empty, the AI's, if the AI may write feedback. Null when
    /// there is none.
    /// </summary>
    public static (string Text, bool FromAi)? FeedbackFor(Exam exam, Submission submission) =>
        !string.IsNullOrWhiteSpace(submission.TeacherComment) ? (submission.TeacherComment, false)
        : exam.AiWritesFeedback && !string.IsNullOrWhiteSpace(submission.AiOverallComment)
            ? (submission.AiOverallComment, true)
        : null;

    /// <summary>The line «13 of 18 points» below the name, or null when the teacher leaves the points out.</summary>
    public static string? PointsLine(Exam exam, Submission submission, bool includePoints) =>
        includePoints && GradeCalculator.Calculate(exam, submission) is var result
            ? T("{0:0.##} of {1:0.##} points", result.Points, result.MaxPoints)
            : null;

    /// <summary>The grade in the small circle below the grade, or null when the student has not given themselves a grade.</summary>
    public static string? SelfAssessmentGrade(Submission submission) =>
        submission.SelfAssessment?.ToString("0.0#", Language.Culture);

    public static byte[] Create(
        Exam exam,
        IEnumerable<Submission> submissions,
        bool includeJustifications,
        IReadOnlyDictionary<Guid, byte[]>? images = null,
        bool includePoints = true,
        PdfColors? colors = null
    )
    {
        return Generate(images, photos =>
            submissions.Select(submission =>
                ComposeSheet(
                    exam,
                    submission,
                    includeJustifications,
                    photos,
                    includePoints,
                    colors ?? PdfColors.Atelier,
                    blank: false
                )
            )
        );
    }

    /// <summary>
    /// The assessment sheet without levels, grade and feedback, for the students to assess themselves. Without works one
    /// sheet with an empty name line, to copy for the class; with works one sheet per work with its name and photo.
    /// </summary>
    public static byte[] CreateBlank(
        Exam exam,
        IEnumerable<Submission>? submissions = null,
        IReadOnlyDictionary<Guid, byte[]>? images = null,
        PdfColors? colors = null
    )
    {
        var works = submissions?.ToList() is { Count: > 0 } list ? list : [new Submission()];
        return Generate(images, photos =>
            works.Select(submission =>
                ComposeSheet(
                    exam,
                    submission,
                    false,
                    photos,
                    false,
                    colors ?? PdfColors.Atelier,
                    blank: true
                )
            )
        );
    }

    private static byte[] Generate(
        IReadOnlyDictionary<Guid, byte[]>? images,
        Func<Photos, IEnumerable<Sheet>> sheets
    )
    {
        using var photos = new Photos(images);
        return PdfDocument.Generate([.. sheets(photos)], Margin, contentTop: 12, spacing: 12);
    }

    /// <summary>
    /// The photos of the works, decoded once for the whole document. A photo is made smaller to 288 dpi at the size it
    /// has on the sheet, so that the PDF stays small.
    /// </summary>
    private sealed class Photos(IReadOnlyDictionary<Guid, byte[]>? images) : IDisposable
    {
        private const float Dpi = 288;
        private readonly Dictionary<Guid, SKImage?> decoded = [];
        private readonly Dictionary<(Guid, float, float), SKImage> scaled = [];

        public bool Has(Guid id) => Original(id) is not null;

        private SKImage? Original(Guid id)
        {
            if (decoded.TryGetValue(id, out var image))
            {
                return image;
            }
            image =
                images is not null && images.TryGetValue(id, out var bytes)
                    ? SKImage.FromEncodedData(bytes)
                    : null;
            decoded[id] = image;
            return image;
        }

        /// <summary>The photo for an area of the given size in points.</summary>
        public SKImage For(Guid id, float width, float height)
        {
            var original = Original(id)
                ?? throw new InvalidOperationException($"The photo {id} is missing.");
            var scale = Math.Min(width / original.Width, height / original.Height) * Dpi / 72;
            if (scale >= 1)
            {
                return original;
            }
            if (scaled.TryGetValue((id, width, height), out var image))
            {
                return image;
            }
            var info = new SKImageInfo(
                Math.Max(1, (int)Math.Round(original.Width * scale)),
                Math.Max(1, (int)Math.Round(original.Height * scale)),
                SKColorType.Rgba8888,
                SKAlphaType.Premul
            );
            using var bitmap = new SKBitmap(info);
            using (var pixmap = bitmap.PeekPixels())
            {
                original.ScalePixels(pixmap, new SKSamplingOptions(SKCubicResampler.Mitchell));
            }
            using var small = SKImage.FromBitmap(bitmap);
            using var jpeg = small.Encode(SKEncodedImageFormat.Jpeg, 75);
            image = SKImage.FromEncodedData(jpeg);
            scaled[(id, width, height)] = image;
            return image;
        }

        public void Dispose()
        {
            foreach (var image in decoded.Values.Concat(scaled.Values))
            {
                image?.Dispose();
            }
        }
    }

    private static TextStyle Style(PdfColors c, float size = 9f) => new(size, SKColor.Parse(c.Ink));

    private static SKColor Color(string hex) => SKColor.Parse(hex);

    private static Sheet ComposeSheet(
        Exam exam,
        Submission submission,
        bool includeJustifications,
        Photos images,
        bool includePoints,
        PdfColors c,
        bool blank
    )
    {
        var sheet = new Sheet();
        var text = Style(c);

        sheet
            .HeaderSlot()
            .PaddingBottom(10)
            .BorderBottom(1, c.Line)
            .Row(0, row =>
            {
                row.RelativeItem()
                    .Column(0, column =>
                    {
                        column
                            .Item()
                            .Text(
                                blank ? T("SELF-ASSESSMENT") : T("ASSESSMENT"),
                                text with
                                {
                                    Size = 7.5f,
                                    Bold = true,
                                    LetterSpacing = 0.15f,
                                    Color = Color(c.Accent),
                                }
                            );
                        column.Item().Text(exam.Title, text with { Size = 17, Bold = true });
                    });
                var place = string.IsNullOrWhiteSpace(exam.SchoolClass)
                    ? ""
                    : T("Class {0}  ·  ", exam.SchoolClass);
                row.AutoItem()
                    .AlignBottom()
                    .AlignRight()
                    .Text(
                        place + exam.Date.ToString(T("dd/MM/yyyy"), Language.Culture),
                        text with
                        {
                            Color = Color(c.InkSoft),
                        }
                    );
            });

        sheet
            .Item()
            .Row(0, row =>
            {
                var photos = submission
                    .Images.OrderBy(i => i.Order)
                    .Select(i => i.Id)
                    .Where(images.Has)
                    .ToList();
                if (photos.Count > 0)
                {
                    row.ConstantItem(PhotoColumnWidth)
                        .Column(6, photoColumn => ComposePhotos(photoColumn, images, photos, c));
                    row.ConstantItem(16);
                }
                row.RelativeItem()
                    .Column(blank ? 0 : 8, summary =>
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

        sheet.Item(
            ComposeTable(
                exam,
                blank ? new Submission() : submission,
                includeJustifications && !blank,
                c
            )
        );

        if (blank)
        {
            sheet
                .Item()
                .Column(0, own =>
                {
                    own.Item().Text(T("My comment"), text with { Size = 9.5f, Bold = true });
                    own.Item().PaddingTop(4).Height(90).Border(0.75f, c.Line, radius: 6);
                });
        }
        else if (ShowsAiLegend(exam, submission, includeJustifications))
        {
            sheet
                .Item()
                .Row(0, legend =>
                {
                    AiBadge(legend.AutoItem().AlignMiddle(), c);
                    legend.ConstantItem(5);
                    legend
                        .RelativeItem()
                        .AlignMiddle()
                        .Text(
                            T(
                                "Suggested by the AI: texts marked like this and levels with a blue ring."
                            ),
                            text with
                            {
                                Size = 7.5f,
                                Color = Color(c.AiInk),
                            }
                        );
                });
        }

        sheet
            .FooterSlot()
            .Column(0, footer =>
            {
                if (!blank && AiNoticeFor(submission) is { } notice)
                {
                    footer
                        .Item()
                        .PaddingBottom(4)
                        .AlignCenter()
                        .Text(notice, text with { Size = 7.5f, Color = Color(c.InkSoft) });
                }
                footer
                    .Item()
                    .AlignCenter()
                    .Text(T("Visual Arts"), text with { Size = 7, Color = Color(c.InkSoft) });
            });

        return sheet;
    }

    private static void ComposePhotos(
        ColumnItems column,
        Photos images,
        List<Guid> photos,
        PdfColors c
    )
    {
        const float padding = 4,
            height = 210;
        column
            .Item()
            .Background("#ffffff")
            .Border(0.5f, c.Line)
            .Padding(padding)
            .MaxHeight(height)
            .Image(images.For(photos[0], PhotoColumnWidth - 2 * padding, height));
        if (photos.Count <= 1)
        {
            return;
        }
        const float spacing = 4,
            thumbnailPadding = 2,
            thumbnailHeight = 48;
        const float thumbnailWidth = (PhotoColumnWidth - 2 * spacing) / 3 - 2 * thumbnailPadding;
        column
            .Item()
            .Row(spacing, row =>
            {
                foreach (var photo in photos.Skip(1).Take(3))
                {
                    row.RelativeItem()
                        .Border(0.5f, c.Line)
                        .Padding(thumbnailPadding)
                        .Height(thumbnailHeight)
                        .Image(images.For(photo, thumbnailWidth, thumbnailHeight));
                }
                for (var i = photos.Count - 1; i < 3; i++)
                {
                    row.RelativeItem();
                }
            });
    }

    private static void ComposeSummary(
        ColumnItems column,
        Exam exam,
        Submission submission,
        bool includePoints,
        PdfColors c
    )
    {
        var grade = GradeCalculator.FinalGrade(exam, submission);
        var text = Style(c);
        var soft = text with { Color = Color(c.InkSoft) };

        column
            .Item()
            .Row(0, row =>
            {
                row.RelativeItem()
                    .Column(0, name =>
                    {
                        name.Item().Text(T("Name"), soft with { Size = 7.5f });
                        name.Item()
                            .Text(
                                submission.StudentName,
                                text with
                                {
                                    Size = 16,
                                    Bold = true,
                                    Italic = true,
                                }
                            );
                        if (PointsLine(exam, submission, includePoints) is { } points)
                        {
                            name.Item().PaddingTop(4).Text(points, soft);
                        }
                    });
                row.ConstantItem(78)
                    .Column(0, stamps =>
                    {
                        GradeStamp(stamps.Item(), grade, c);
                        if (SelfAssessmentGrade(submission) is { } self)
                        {
                            SelfAssessmentStamp(stamps.Item().PaddingTop(5), self, c);
                        }
                    });
            });

        if (FeedbackFor(exam, submission) is var (comment, fromAi))
        {
            column
                .Item()
                .Background(fromAi ? c.AiWash : c.Paper, radius: 6)
                .Padding(10)
                .Column(0, feedback =>
                {
                    feedback
                        .Item()
                        .Row(0, head =>
                        {
                            if (fromAi)
                            {
                                AiBadge(head.AutoItem().AlignMiddle(), c);
                                head.ConstantItem(5);
                            }
                            head.AutoItem()
                                .AlignMiddle()
                                .Text(
                                    T("Feedback"),
                                    text with
                                    {
                                        Size = 9.5f,
                                        Bold = true,
                                        Color = Color(fromAi ? c.Ai : c.Ink),
                                    }
                                );
                        });
                    feedback
                        .Item()
                        .PaddingTop(3)
                        .Text(
                            comment,
                            text with
                            {
                                LineHeight = 1.35f,
                                Color = Color(fromAi ? c.AiInk : c.Ink),
                            }
                        );
                });
        }
    }

    /// <summary>The grade that the teacher set, large in a circle.</summary>
    private static void GradeStamp(Slot slot, decimal? grade, PdfColors c)
    {
        var text = Style(c);
        slot.Height(78)
            .Border(2.5f, c.Grade, radius: 39)
            .AlignCenter()
            .AlignMiddle()
            .Column(0, stamp =>
            {
                stamp
                    .Item()
                    .AlignCenter()
                    .Text(
                        grade is null ? "–" : grade.Value.ToString("0.0#", Language.Culture),
                        text with
                        {
                            Size = 26,
                            Bold = true,
                            Color = Color(c.Grade),
                        }
                    );
                stamp
                    .Item()
                    .AlignCenter()
                    .Text(
                        T("GRADE"),
                        text with
                        {
                            Size = 6.5f,
                            Bold = true,
                            LetterSpacing = 0.15f,
                            Color = Color(c.Grade),
                        }
                    );
            });
    }

    /// <summary>
    /// The grade that the student gave themselves: a smaller, thinner circle below the grade, so that the two grades
    /// can be compared at a glance, with its label below it. It never counts for the grade.
    /// </summary>
    private static void SelfAssessmentStamp(Slot slot, string self, PdfColors c)
    {
        const float size = 44;
        var soft = Style(c) with { Color = Color(c.InkSoft) };
        slot.Column(0, stamp =>
        {
            stamp
                .Item()
                .AlignCenter()
                .Width(size)
                .Height(size)
                .Border(1.25f, c.InkSoft, radius: size / 2)
                .AlignCenter()
                .AlignMiddle()
                .Text(self, soft with { Size = 14, Bold = true });
            stamp
                .Item()
                .PaddingTop(3)
                .AlignCenter()
                .Text(
                    T("SELF-ASSESSMENT"),
                    soft with
                    {
                        Size = 5.5f,
                        Bold = true,
                        LetterSpacing = 0.05f,
                    }
                );
        });
    }

    /// <summary>For the self-assessment: the name (or a line to write it on) and an empty circle for the own grade.</summary>
    private static void ComposeBlankSummary(ColumnItems column, Submission submission, PdfColors c)
    {
        var text = Style(c);
        column
            .Item()
            .Row(0, row =>
            {
                row.RelativeItem()
                    .Column(0, name =>
                    {
                        name.Item()
                            .Text(T("Name"), text with { Size = 7.5f, Color = Color(c.InkSoft) });
                        if (string.IsNullOrWhiteSpace(submission.StudentName))
                        {
                            name.Item()
                                .PaddingTop(22)
                                .PaddingRight(20)
                                .BorderBottom(0.75f, c.InkSoft);
                        }
                        else
                        {
                            name.Item()
                                .Text(
                                    submission.StudentName,
                                    text with
                                    {
                                        Size = 16,
                                        Bold = true,
                                        Italic = true,
                                    }
                                );
                        }
                    });
                row.ConstantItem(78)
                    .Height(78)
                    .Border(2.5f, c.Grade, radius: 39)
                    .AlignCenter()
                    .AlignBottom()
                    .PaddingBottom(12)
                    .Text(
                        T("MY GRADE"),
                        text with
                        {
                            Size = 6.5f,
                            Bold = true,
                            LetterSpacing = 0.15f,
                            Color = Color(c.Grade),
                        }
                    );
            });
    }

    private static Table ComposeTable(
        Exam exam,
        Submission submission,
        bool includeJustifications,
        PdfColors c
    )
    {
        var text = Style(c);
        var table = new Table([6, .. LevelText.AllDescending.Select(_ => 1.1f)]);

        HeaderCell(table.HeaderCell(), c)
            .AlignBottom()
            .Text(T("Criterion"), text with { Bold = true });
        foreach (var level in LevelText.AllDescending)
        {
            HeaderCell(LevelSeparator(table.HeaderCell(), level, c), c)
                .Column(0, cell =>
                {
                    cell.Item()
                        .AlignCenter()
                        .Width(22)
                        .Height(4)
                        .Background(c.LevelColor(level), radius: 2);
                    cell.Item()
                        .PaddingTop(3)
                        .AlignCenter()
                        .Text(LevelText.Label(level), text with { Size = 7.5f, Bold = true });
                    cell.Item()
                        .AlignCenter()
                        .Text(
                            LevelText.Short(level),
                            text with
                            {
                                Size = 6.5f,
                                Color = Color(c.InkSoft),
                            }
                        );
                });
        }

        foreach (var category in exam.Categories.OrderBy(k => k.Order))
        {
            table
                .Cell()
                .PaddingTop(6)
                .PaddingBottom(3)
                .PaddingHorizontal(4)
                .Text(
                    category.Name,
                    text with
                    {
                        Size = 10,
                        Bold = true,
                        Italic = true,
                        Color = Color(c.Accent),
                    }
                );
            foreach (var level in LevelText.AllDescending)
            {
                LevelSeparator(table.Cell(), level, c);
            }
            foreach (var criterion in category.Criteria.OrderBy(k => k.Order))
            {
                var assessment = submission.Assessments.FirstOrDefault(a =>
                    a.CriterionId == criterion.Id
                );
                BodyCell(table.Cell(), c)
                    .Column(0, cell =>
                    {
                        cell.Item().Text(criterion.Text, text);
                        if (
                            includeJustifications
                            && assessment is { AiJustification.Length: > 0 }
                            && KeepsAiLevel(assessment)
                        )
                        {
                            cell.Item()
                                .PaddingTop(2)
                                .Row(0, justification =>
                                {
                                    AiBadge(justification.AutoItem().PaddingTop(1), c);
                                    justification.ConstantItem(4);
                                    justification
                                        .RelativeItem()
                                        .Text(
                                            assessment.AiJustification,
                                            text with
                                            {
                                                Size = 7.5f,
                                                Italic = true,
                                                Color = Color(c.AiInk),
                                            }
                                        );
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
                        LevelSeparator(table.Cell(span: 2), level, c)
                            .BorderBottom(0.5f, c.Line)
                            .Layers(layers =>
                            {
                                layers
                                    .Layer()
                                    .Row(0, columns =>
                                    {
                                        columns.RelativeItem().BorderRight(0.5f, c.Line);
                                        columns.RelativeItem();
                                    });
                                Mark(
                                    layers
                                        .PrimaryLayer()
                                        .PaddingVertical(4)
                                        .AlignCenter()
                                        .AlignMiddle(),
                                    level,
                                    lower,
                                    FromAi(assessment),
                                    c
                                );
                            });
                        continue;
                    }
                    var cell = BodyCell(LevelSeparator(table.Cell(), level, c), c)
                        .AlignCenter()
                        .AlignMiddle();
                    if (chosen)
                    {
                        Mark(cell, level, level, FromAi(assessment!), c);
                    }
                }
            }
        }
        return table;
    }

    /// <summary>
    /// The cross on a level: a circle in the colour of the level. Between two levels its left half has the colour of
    /// the higher level and its right half the colour of the lower one. When the teacher kept the AI's level, a blue
    /// ring goes around the mark, like the dashed blue border in the app.
    /// </summary>
    private static void Mark(Slot slot, Level upper, Level lower, bool fromAi, PdfColors c)
    {
        const float size = 18;
        var ink = upper == lower ? c.MarkInk(upper) : c.Ink;
        if (fromAi)
        {
            slot = slot.Width(size + 6)
                .Height(size + 6)
                .Border(1.5f, c.Ai, radius: (size + 6) / 2)
                .Padding(2)
                .AlignCenter()
                .AlignMiddle();
        }
        slot.Width(size)
            .Height(size)
            .Layers(layers =>
            {
                layers.Layer().Background(c.LevelColor(lower), radius: size / 2);
                if (upper != lower)
                {
                    layers
                        .Layer()
                        .Row(0, halves =>
                        {
                            halves
                                .RelativeItem()
                                .Background(
                                    c.LevelColor(upper),
                                    new Corners(size / 2, 0, 0, size / 2)
                                );
                            halves.RelativeItem();
                        });
                }
                layers
                    .PrimaryLayer()
                    .AlignCenter()
                    .AlignMiddle()
                    .Text("X", Style(c) with { Bold = true, Color = Color(ink) });
            });
    }

    /// <summary>A thin vertical line between two level columns; none on the left of the first level.</summary>
    private static Slot LevelSeparator(Slot slot, Level level, PdfColors c) =>
        level == LevelText.AllDescending[0] ? slot : slot.BorderLeft(0.5f, c.Line);

    /// <summary>The small blue «KI» / «AI» tag that marks what the AI wrote or suggested.</summary>
    private static void AiBadge(Slot slot, PdfColors c) =>
        slot.Background(c.Ai, radius: 3)
            .PaddingHorizontal(3)
            .PaddingVertical(0.5f)
            .Text(
                T("AI"),
                Style(c, 6) with
                {
                    Bold = true,
                    LetterSpacing = 0.05f,
                    Color = SKColors.White,
                }
            );

    /// <summary>The level comes from the AI and the teacher did not change it.</summary>
    private static bool FromAi(CriterionAssessment assessment) =>
        assessment.TeacherLevel is null && assessment.AiLevel is not null;

    /// <summary>The level is still the AI's, so its justification still fits.</summary>
    private static bool KeepsAiLevel(CriterionAssessment assessment) =>
        assessment.TeacherLevel is null
        || assessment.AiSuggests(assessment.TeacherLevel.Value, assessment.EffectiveBetween);

    /// <summary>
    /// The line that explains the AI marks. Only with the AI's justifications: without them the teacher wants a sheet
    /// without AI details; the notice in the footer still says that AI helped.
    /// </summary>
    public static bool ShowsAiLegend(
        Exam exam,
        Submission submission,
        bool includeJustifications
    ) => includeJustifications && HasAiContent(exam, submission, includeJustifications);

    private static bool HasAiContent(
        Exam exam,
        Submission submission,
        bool includeJustifications
    ) =>
        submission.Assessments.Any(FromAi)
        || (
            exam.AiWritesFeedback
            && string.IsNullOrWhiteSpace(submission.TeacherComment)
            && !string.IsNullOrWhiteSpace(submission.AiOverallComment)
        )
        || (
            includeJustifications
            && submission.Assessments.Any(a => a.AiJustification.Length > 0 && KeepsAiLevel(a))
        );

    private static Slot HeaderCell(Slot slot, PdfColors c) =>
        slot.BorderBottom(1, c.Ink).PaddingVertical(4).PaddingHorizontal(4);

    private static Slot BodyCell(Slot slot, PdfColors c) =>
        slot.BorderBottom(0.5f, c.Line).PaddingVertical(4).PaddingHorizontal(4);
}
