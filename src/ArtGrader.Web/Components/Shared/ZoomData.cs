using System.Text.Json;
using ArtGrader.Core.Domain;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.Components.Shared;

/// <summary>The data attributes that make an element open the photos of a work in the zoom overlay (artGrader.zoom).</summary>
public static class ZoomData
{
    public static Dictionary<string, object> For(Submission submission, int start = 0) =>
        new()
        {
            ["data-zoom"] = JsonSerializer.Serialize(submission.Images.Select(ImageUrls.Covered)),
            ["data-zoom-start"] = Math.Clamp(start, 0, Math.Max(0, submission.Images.Count - 1)),
            ["data-zoom-label"] = T("Photo of the work by {0}", submission.StudentName),
            ["data-zoom-hint"] = T("Scroll to zoom · drag to move · click to close"),
            ["data-zoom-previous"] = T("Previous photo"),
            ["data-zoom-next"] = T("Next photo"),
        };
}
