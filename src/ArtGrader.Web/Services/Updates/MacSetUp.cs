using ArtGrader.Core.Storage;

namespace ArtGrader.Web.Services.Updates;

/// <summary>
/// At each start on the Mac: puts the link into /Applications and the entry into the Dock, if they are missing (see
/// <see cref="MacIntegration"/>). So an app that was installed or updated by an older version gets them too.
/// </summary>
public sealed class MacSetUp(UpdateTarget target, AppPaths paths, ILogger<MacSetUp> logger)
    : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!OperatingSystem.IsMacOS() || target.InstallPath is not { } bundle)
        {
            return Task.CompletedTask;
        }
        return Task.Run(
            () =>
            {
                var mac = MacIntegration.ForThisComputer();
                var linked = mac.LinkIntoApplications(bundle, "/Applications");
                var docked = mac.AddToDockOnce(bundle, paths.Root);
                logger.LogInformation(
                    "Mac set-up: link in /Applications {Linked}, Dock entry added {Docked}.",
                    linked,
                    docked
                );
            },
            stoppingToken
        );
    }
}
