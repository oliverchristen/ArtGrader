using ArtGrader.Core.Domain;
using ArtGrader.Web.Data;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.Services;

/// <summary>
/// Copies an assignment: task, teaching material, assessment sheet, criteria, class list and settings. With the works,
/// only their photos and names: the copy is assessed anew, for example for a parallel class or with other criteria.
/// </summary>
public sealed class ExamDuplicator(ExamRepository repository, FileStore files)
{
    public async Task<Guid?> DuplicateAsync(Guid examId, bool withWorks)
    {
        var source = await repository.GetAsync(examId);
        if (source is null)
        {
            return null;
        }

        var copy = new Exam
        {
            Title = T("{0} (copy)", source.Title),
            SchoolClass = source.SchoolClass,
            Date = source.Date,
            ExerciseText = source.ExerciseText,
            RubricText = source.RubricText,
            LessonText = source.LessonText,
            Settings = new GradingSettings
            {
                PointsExceeded = source.Settings.PointsExceeded,
                PointsMet = source.Settings.PointsMet,
                PointsPartlyMet = source.Settings.PointsPartlyMet,
                PointsNotMet = source.Settings.PointsNotMet,
                RoundingStep = source.Settings.RoundingStep,
                MinGrade = source.Settings.MinGrade,
                MaxGrade = source.Settings.MaxGrade,
            },
            LocalOnly = source.LocalOnly,
            WithoutAi = source.WithoutAi,
            WithoutAiFeedback = source.WithoutAiFeedback,
            ClassList = source.ClassList,
        };
        copy.ExerciseFile = await CopyAsync(source.ExerciseFile, copy.Id);
        copy.RubricFile = await CopyAsync(source.RubricFile, copy.Id);
        copy.LessonFile = await CopyAsync(source.LessonFile, copy.Id);

        foreach (var page in source.Pages)
        {
            if (await files.CopyToExamAsync(page.RelativePath, copy.Id) is { } path)
            {
                copy.Pages.Add(
                    new DocumentPage
                    {
                        ExamId = copy.Id,
                        Kind = page.Kind,
                        Order = page.Order,
                        RelativePath = path,
                        Covers = [.. page.Covers.Select(Copy)],
                        Crop = page.Crop is null ? null : Copy(page.Crop),
                    }
                );
            }
        }

        foreach (var category in source.Categories)
        {
            var categoryCopy = new RubricCategory
            {
                ExamId = copy.Id,
                Name = category.Name,
                Order = category.Order,
            };
            categoryCopy.Criteria.AddRange(
                category.Criteria.Select(criterion => new RubricCriterion
                {
                    CategoryId = categoryCopy.Id,
                    Text = criterion.Text,
                    Weight = criterion.Weight,
                    AssessedBy = criterion.AssessedBy,
                    Order = criterion.Order,
                    Competence = criterion.Competence,
                })
            );
            copy.Categories.Add(categoryCopy);
        }

        if (withWorks)
        {
            foreach (var submission in source.Submissions)
            {
                var work = new Submission
                {
                    ExamId = copy.Id,
                    StudentName = submission.StudentName,
                    HasPlaceholderName = submission.HasPlaceholderName,
                    CreatedAt = submission.CreatedAt,
                };
                foreach (var image in submission.Images)
                {
                    if (await files.CopyToExamAsync(image.RelativePath, copy.Id) is { } path)
                    {
                        work.Images.Add(
                            new SubmissionImage
                            {
                                SubmissionId = work.Id,
                                OriginalName = image.OriginalName,
                                RelativePath = path,
                                Order = image.Order,
                                Covers = [.. image.Covers.Select(Copy)],
                                Crop = image.Crop is null ? null : Copy(image.Crop),
                            }
                        );
                    }
                }
                copy.Submissions.Add(work);
            }
        }

        await repository.AddExamAsync(copy);
        return copy.Id;
    }

    private async Task<StoredFile?> CopyAsync(StoredFile? file, Guid examId) =>
        file is not null && await files.CopyToExamAsync(file.RelativePath, examId) is { } path
            ? new StoredFile
            {
                OriginalName = file.OriginalName,
                RelativePath = path,
                ContentType = file.ContentType,
            }
            : null;

    private static CoverArea Copy(CoverArea area) =>
        new()
        {
            X = area.X,
            Y = area.Y,
            Width = area.Width,
            Height = area.Height,
        };
}
