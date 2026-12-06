# winget manifests

The manifests for [winget](https://learn.microsoft.com/windows/package-manager/) as they are submitted to
[microsoft/winget-pkgs](https://github.com/microsoft/winget-pkgs) (folder `manifests/o/OliverChristen/ArtGrader/<version>`).

After a release, the job `packages` in `.github/workflows/build.yml` sets the new version and the SHA-256 in these
manifests with `build/update-packages.py` and commits them to `main`. Then submit them from a PC with the GitHub CLI
(`gh`), logged in as the maintainer, who has a fork of winget-pkgs:

```powershell
git pull
winget validate --manifest build/winget/manifest
python build/winget/submit.py --dry-run
python build/winget/submit.py
```

If a pull request for ArtGrader is still open, the script changes it to the new version. Otherwise it opens a new
one. The release workflow cannot do this step: the "Microsoft Open Source" enterprise on GitHub refuses classic
personal access tokens that are valid for more than 8 days, and fine-grained tokens cannot open pull requests in a
repository of another owner. The login of `gh` is not such a token, so it works.

To test the installation on Windows: `winget install --manifest build/winget/manifest`.
