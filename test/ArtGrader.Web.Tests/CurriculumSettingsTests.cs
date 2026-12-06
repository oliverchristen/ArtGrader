using ArtGrader.Core.Domain;
using ArtGrader.Core.Storage;
using ArtGrader.Web.Services;
using Microsoft.AspNetCore.DataProtection;

namespace ArtGrader.Web.Tests;

public sealed class CurriculumSettingsTests : IDisposable
{
    private readonly string root = Path.Combine(
        Path.GetTempPath(),
        $"artgrader-curriculum-{Guid.NewGuid():N}"
    );

    public void Dispose() => Directory.Delete(root, recursive: true);

    [Fact]
    public void The_chosen_curriculum_is_kept_after_a_restart()
    {
        var paths = new AppPaths(root);
        new SettingsStore(paths, new EphemeralDataProtectionProvider()).SaveCurriculum(
            CurriculumKind.Per
        );

        var settings = new SettingsStore(paths, new EphemeralDataProtectionProvider());

        Assert.Equal(CurriculumKind.Per, settings.Curriculum);
    }

    [Fact]
    public void Without_a_choice_no_curriculum_is_stored()
    {
        var settings = new SettingsStore(new AppPaths(root), new EphemeralDataProtectionProvider());

        Assert.Null(settings.Curriculum);
    }
}
