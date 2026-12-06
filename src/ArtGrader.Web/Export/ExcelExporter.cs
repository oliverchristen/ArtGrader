using ArtGrader.Core.Domain;
using ArtGrader.Core.Grading;
using ArtGrader.Core.Localization;
using ClosedXML.Excel;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.Export;

public static class ExcelExporter
{
    /// <summary>
    /// The grade list. Each level appears as in the grade list of the app: its sign on its colour; a level between two
    /// levels has the stripes of both colours.
    /// </summary>
    public static byte[] Create(Exam exam, PdfColors? colors = null)
    {
        var c = colors ?? PdfColors.Atelier;
        using var workbook = new XLWorkbook();
        var criteria = exam.OrderedCriteria().ToList();
        var categoryNames = exam
            .Categories.SelectMany(category => category.Criteria.Select(k => (k.Id, category.Name)))
            .ToDictionary(x => x.Id, x => x.Name);

        var sheet = workbook.Worksheets.Add(T("Grades"));
        sheet.Cell(1, 1).Value = exam.Title;
        sheet.Cell(1, 1).Style.Font.Bold = true;
        sheet.Cell(1, 1).Style.Font.FontSize = 14;
        sheet.Cell(2, 1).Value =
            $"{exam.SchoolClass} · {exam.Date.ToString(T("dd/MM/yyyy"), Language.Culture)}";

        const int headerRow = 4;
        var column = 1;
        sheet.Cell(headerRow, column++).Value = T("Name");
        for (var i = 0; i < criteria.Count; i++)
        {
            sheet.Cell(headerRow, column).Value = T("C{0}", i + 1);
            sheet
                .Cell(headerRow, column)
                .GetComment()
                .AddText($"{categoryNames[criteria[i].Id]}: {criteria[i].Text}");
            column++;
        }
        var pointsColumn = column++;
        var gradeColumn = column++;
        var selfColumn = column++;
        var statusColumn = column;
        sheet.Cell(headerRow, pointsColumn).Value = T("Points");
        sheet.Cell(headerRow, gradeColumn).Value = T("Grade");
        sheet.Cell(headerRow, selfColumn).Value = T("Self-assessment");
        sheet
            .Cell(headerRow, selfColumn)
            .GetComment()
            .AddText(T("The student's own grade. Not part of any grade."));
        sheet.Cell(headerRow, statusColumn).Value = T("Status");
        sheet.Row(headerRow).Style.Font.Bold = true;

        var row = headerRow + 1;
        foreach (var submission in exam.Submissions)
        {
            sheet.Cell(row, 1).Value = submission.StudentName;
            for (var i = 0; i < criteria.Count; i++)
            {
                var assessment = submission.Assessments.FirstOrDefault(a =>
                    a.CriterionId == criteria[i].Id
                );
                if (assessment?.EffectiveLevel is { } level)
                {
                    PaintLevel(sheet.Cell(row, i + 2), level, assessment.EffectiveBetween, c);
                }
            }
            var result = GradeCalculator.Calculate(exam, submission);
            sheet.Cell(row, pointsColumn).Value = $"{result.Points:0.##} / {result.MaxPoints:0.##}";
            var grade = GradeCalculator.FinalGrade(exam, submission);
            if (grade is not null)
            {
                sheet.Cell(row, gradeColumn).Value = grade.Value;
                sheet.Cell(row, gradeColumn).Style.NumberFormat.Format = "0.0#";
            }
            if (submission.SelfAssessment is { } self)
            {
                sheet.Cell(row, selfColumn).Value = self;
                sheet.Cell(row, selfColumn).Style.NumberFormat.Format = "0.0#";
            }
            sheet.Cell(row, statusColumn).Value = LevelText.Label(submission.Status);
            row++;
        }

        var table = sheet.Range(headerRow, 1, Math.Max(headerRow + 1, row - 1), statusColumn);
        table.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        table.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        sheet.Columns().AdjustToContents();

        // The key to the signs, below the table.
        var keyRow = row + 1;
        foreach (var (level, between) in LevelsWithBetween())
        {
            PaintLevel(sheet.Cell(keyRow, 1), level, between, c);
            sheet.Cell(keyRow, 2).Value = LevelText.Label(level, between);
            keyRow++;
        }

        var legend = workbook.Worksheets.Add(T("Criteria"));
        legend.Cell(1, 1).Value = T("Code");
        legend.Cell(1, 2).Value = T("Category");
        legend.Cell(1, 3).Value = T("Criterion");
        legend.Cell(1, 4).Value = T("Weight");
        legend.Cell(1, 5).Value = T("Assessed by");
        legend.Row(1).Style.Font.Bold = true;
        for (var i = 0; i < criteria.Count; i++)
        {
            legend.Cell(i + 2, 1).Value = T("C{0}", i + 1);
            legend.Cell(i + 2, 2).Value = categoryNames[criteria[i].Id];
            legend.Cell(i + 2, 3).Value = criteria[i].Text;
            legend.Cell(i + 2, 4).Value = criteria[i].Weight;
            legend.Cell(i + 2, 5).Value =
                criteria[i].AssessedBy == AssessedBy.Teacher ? T("Teacher") : T("AI suggestion");
        }
        legend.Column(3).Width = 90;
        legend.Column(3).Style.Alignment.WrapText = true;
        legend.Columns(1, 2).AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    /// <summary>The four levels from the top, each followed by the level between it and the next lower one.</summary>
    private static IEnumerable<(Level Level, bool Between)> LevelsWithBetween()
    {
        foreach (var level in LevelText.AllDescending)
        {
            if (level != Level.Exceeded)
            {
                yield return (level, true);
            }
            yield return (level, false);
        }
    }

    private static void PaintLevel(IXLCell cell, Level level, bool between, PdfColors c)
    {
        between = between && level != Level.Exceeded;
        cell.Value = LevelText.Sign(level, between);
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        cell.Style.Font.Bold = true;
        if (between)
        {
            // Stripes of both colours, as the two-coloured dot in the app.
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml(c.LevelColor(level));
            cell.Style.Fill.PatternColor = XLColor.FromHtml(c.LevelColor(level + 1));
            cell.Style.Fill.PatternType = XLFillPatternValues.LightUp;
            cell.Style.Font.FontColor = XLColor.FromHtml(c.Ink);
        }
        else
        {
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml(c.LevelColor(level));
            cell.Style.Font.FontColor = XLColor.FromHtml(c.MarkInk(level));
        }
    }
}
