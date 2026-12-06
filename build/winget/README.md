# winget manifests

The manifests for [winget](https://learn.microsoft.com/windows/package-manager/) as they are submitted to
[microsoft/winget-pkgs](https://github.com/microsoft/winget-pkgs) (folder `manifests/o/OliverChristen/ArtGrader/<version>`).
For a new release, change `PackageVersion`, `ReleaseDate`, `InstallerUrl`, `InstallerSha256` and `ReleaseNotesUrl`.
GitHub shows the SHA-256 of each release file: `gh api repos/oliverchristen/ArtGrader/releases/tags/v<version> -q '.assets[]|.name+" "+.digest'`.

Check the manifests on Windows before the submission:

```powershell
winget validate build/winget/manifest
winget install --manifest build/winget/manifest
```
