"""Sets a release in the Homebrew cask (Casks/artgrader.rb) and the winget manifests (build/winget/manifest).

Usage: python build/update-packages.py 1.2.0

The SHA-256 values come from the GitHub release v<version>, so the release files must be uploaded first. Needs the
GitHub CLI (gh). The release job in .github/workflows/build.yml runs this script after each release.
"""

import datetime
import json
import os
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
REPOSITORY = os.environ.get("GITHUB_REPOSITORY", "oliverchristen/ArtGrader")


def digests(version: str) -> dict[str, str]:
    release = json.loads(
        subprocess.run(
            ["gh", "api", f"repos/{REPOSITORY}/releases/tags/v{version}"],
            check=True,
            capture_output=True,
            text=True,
        ).stdout
    )
    result = {}
    for asset in release["assets"]:
        digest = asset.get("digest") or ""
        if not digest.startswith("sha256:"):
            raise SystemExit(f"GitHub gives no SHA-256 for {asset['name']}.")
        result[asset["name"]] = digest.removeprefix("sha256:")
    return result


def replace(path: Path, changes: list[tuple[str, str]]) -> None:
    text = path.read_text(encoding="utf-8")
    for pattern, value in changes:
        text, count = re.subn(pattern, lambda match: match.group(1) + value, text, flags=re.MULTILINE)
        if count != 1:
            raise SystemExit(f"{path.name}: expected one match for {pattern}, found {count}.")
    path.write_text(text, encoding="utf-8", newline="\n")


def main(version: str) -> None:
    sha = digests(version)
    replace(
        ROOT / "Casks/artgrader.rb",
        [
            (r'^(  version ")[^"]+', version),
            (r'^(  sha256 arm:   ")[0-9a-f]+', sha["ArtGrader-osx-arm64.zip"]),
            (r'^(         intel: ")[0-9a-f]+', sha["ArtGrader-osx-x64.zip"]),
        ],
    )
    manifests = ROOT / "build/winget/manifest"
    for manifest in manifests.glob("*.yaml"):
        replace(manifest, [(r"^(PackageVersion: ).+", version)])
    replace(
        manifests / "OliverChristen.ArtGrader.installer.yaml",
        [
            (r"^(ReleaseDate: ).+", datetime.date.today().isoformat()),
            (r"^(  InstallerUrl: https://github.com/[^/]+/[^/]+/releases/download/v)[^/]+", version),
            (r"^(  InstallerSha256: ).+", sha["ArtGrader-win-x64.zip"].upper()),
        ],
    )
    replace(
        manifests / "OliverChristen.ArtGrader.locale.en-US.yaml",
        [(r"^(ReleaseNotesUrl: https://github.com/[^/]+/[^/]+/releases/tag/v).+", version)],
    )
    print(f"Set ArtGrader {version} in the Homebrew cask and the winget manifests.")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        raise SystemExit(__doc__)
    main(sys.argv[1])
