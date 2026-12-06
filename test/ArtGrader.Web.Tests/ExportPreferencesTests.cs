using ArtGrader.Core.Storage;
using ArtGrader.Web.Services;
using Microsoft.AspNetCore.DataProtection;

namespace ArtGrader.Web.Tests;

public sealed class ExportPreferencesTests : IDisposable
{
    private readonly string root = Path.Combine(
        Path.GetTempPath(),
        $"artgrader-export-{Guid.NewGuid():N}"
    );

    public void Dispose() => Directory.Delete(root, recursive: true);

    private SettingsStore Settings() =>
        new(new AppPaths(root), new EphemeralDataProtectionProvider());

    [Fact]
    public void Without_a_choice_the_sheets_show_the_points_but_not_the_justifications()
    {
        var settings = Settings();

        Assert.True(settings.ExportPoints);
        Assert.False(settings.ExportJustifications);
    }

    [Fact]
    public void The_last_choice_is_kept_for_the_next_assignments_and_after_a_restart()
    {
        Settings().SaveExportOptions(points: false, justifications: true);

        var later = Settings();

        Assert.False(later.ExportPoints);
        Assert.True(later.ExportJustifications);
    }
}
