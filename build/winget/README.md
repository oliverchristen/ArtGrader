# winget manifests

The manifests for [winget](https://learn.microsoft.com/windows/package-manager/) as they are submitted to
[microsoft/winget-pkgs](https://github.com/microsoft/winget-pkgs) (folder `manifests/o/OliverChristen/ArtGrader/<version>`).
After a release, the jobs `packages` and `winget` in `.github/workflows/build.yml` set the new version with
`build/update-packages.py` and submit the manifests with wingetcreate (secret `WINGET_TOKEN`). To do it by hand:
`python build/update-packages.py <version>`, then submit the folder `manifest` with
`wingetcreate submit build/winget/manifest`.

Check the manifests on Windows before the submission:

```powershell
winget validate build/winget/manifest
winget install --manifest build/winget/manifest
```
