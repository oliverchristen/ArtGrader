using ArtGrader.Core.Storage;
using ArtGrader.Web.Services;
using Microsoft.AspNetCore.DataProtection;

namespace ArtGrader.Web.Tests;

public sealed class ThemeSettingsTests : IDisposable
{
    private readonly string root = Path.Combine(
        Path.GetTempPath(),
        $"artgrader-theme-{Guid.NewGuid():N}"
    );

    public void Dispose() => Directory.Delete(root, recursive: true);

    [Fact]
    public void The_spray_theme_saved_under_its_former_name_still_loads_with_the_other_settings()
    {
        var paths = new AppPaths(root);
        Directory.CreateDirectory(Path.GetDirectoryName(paths.SettingsFile)!);
        File.WriteAllText(paths.SettingsFile, """{ "Theme": "Naegeli", "ExportPoints": false }""");

        var settings = new SettingsStore(paths, new EphemeralDataProtectionProvider());

        Assert.Equal(AppTheme.Spray, settings.Theme);
        Assert.False(settings.ExportPoints);
    }
}
