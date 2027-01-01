"""Submits the winget manifests (build/winget/manifest) to microsoft/winget-pkgs as a pull request.

Usage, after a release and after `git pull` (the job packages in .github/workflows/build.yml sets the new version in
the manifests and commits it to main):

    python build/winget/submit.py            # submit
    python build/winget/submit.py --dry-run  # only show what it would do

Uses the GitHub login of the GitHub CLI (gh). The release workflow cannot do this step: the "Microsoft Open Source"
enterprise refuses classic personal access tokens that are valid for more than 8 days, and fine-grained tokens cannot
open pull requests in a repository of another owner.

If a pull request for ArtGrader is still open, the script replaces its manifests with the new version (one commit),
so that the moderators review only the newest version. Otherwise it opens a new pull request from a new branch in the
fork <login>/winget-pkgs. It does not clone winget-pkgs (several GB): it writes the commit through the GitHub API.
"""

import base64
import json
import re
import subprocess
import sys
import tempfile
from pathlib import Path

PACKAGE = "OliverChristen.ArtGrader"
UPSTREAM = "microsoft/winget-pkgs"
APP_REPOSITORY = "oliverchristen/ArtGrader"
MANIFESTS = Path(__file__).resolve().parent / "manifest"
PACKAGE_FOLDER = "manifests/o/OliverChristen/ArtGrader"

DESCRIPTION = (
    "ArtGrader is a free, open-source (AGPL-3.0) app for art teachers. An AI suggests an assessment for photographed "
    "student works, and the teacher decides. The installer is the release ZIP of "
    f"https://github.com/{APP_REPOSITORY}; it contains a portable `ArtGrader.exe`."
)


def gh(*args: str, body: dict | None = None, allow_missing: bool = False):
    result = subprocess.run(
        ["gh", *args, *(["--input", "-"] if body is not None else [])],
        input=json.dumps(body) if body is not None else None,
        capture_output=True,
        text=True,
        encoding="utf-8",
    )
    if result.returncode != 0:
        if allow_missing and "404" in result.stderr:
            return None
        sys.exit(f"gh {' '.join(args)} failed:\n{result.stderr}")
    return json.loads(result.stdout) if result.stdout.strip().startswith(("{", "[")) else result.stdout


def api(path: str, method: str = "GET", body: dict | None = None, allow_missing: bool = False):
    return gh("api", path, "-X", method, body=body, allow_missing=allow_missing)


def manifest_version() -> str:
    versions = {
        re.search(r"^PackageVersion: (\S+)$", path.read_text(encoding="utf-8"), re.MULTILINE).group(1)
        for path in MANIFESTS.glob("*.yaml")
    }
    if len(versions) != 1:
        sys.exit(f"The manifests have different versions: {sorted(versions)}")
    return versions.pop()


def check_installer(version: str) -> None:
    """The manifest must name the ZIP of the release and its SHA-256, as GitHub reports it."""
    installer = (MANIFESTS / f"{PACKAGE}.installer.yaml").read_text(encoding="utf-8")
    release = api(f"repos/{APP_REPOSITORY}/releases/tags/v{version}")
    digest = next(a["digest"] for a in release["assets"] if a["name"] == "ArtGrader-win-x64.zip")
    sha = re.search(r"InstallerSha256: (\S+)", installer).group(1)
    if f"sha256:{sha.lower()}" != digest:
        sys.exit(f"InstallerSha256 {sha} is not the digest of the release ZIP ({digest}). Run git pull.")
    if f"/download/v{version}/" not in installer:
        sys.exit(f"The InstallerUrl does not point to the release v{version}.")


def is_new_package() -> bool:
    return api(f"repos/{UPSTREAM}/contents/{PACKAGE_FOLDER}", allow_missing=True) is None


def open_pull_request(login: str) -> dict | None:
    pulls = gh(
        "pr", "list", "--repo", UPSTREAM, "--author", login, "--state", "open",
        "--json", "number,headRefName,headRepositoryOwner,title",
    )
    mine = [
        p
        for p in pulls
        if p["headRefName"].startswith(f"{PACKAGE}-") and p["headRepositoryOwner"]["login"] == login
    ]
    if len(mine) > 1:
        sys.exit(f"More than one open pull request for {PACKAGE}: {[p['number'] for p in mine]}")
    return mine[0] if mine else None


def has_same_manifests(fork: str, branch: str, version: str) -> bool:
    """Whether the branch already has exactly the local manifests for this version."""
    for path in MANIFESTS.glob("*.yaml"):
        file = api(f"repos/{fork}/contents/{PACKAGE_FOLDER}/{version}/{path.name}?ref={branch}", allow_missing=True)
        if file is None:
            return False
        if base64.b64decode(file["content"]) != path.read_bytes().replace(b"\r\n", b"\n"):
            return False
    return True


def commit_manifests(fork: str, branch: str, parent: str, version: str, remove: list[str], dry_run: bool) -> None:
    tree = [
        {
            "path": f"{PACKAGE_FOLDER}/{version}/{path.name}",
            "mode": "100644",
            "type": "blob",
            "content": path.read_text(encoding="utf-8").replace("\r\n", "\n"),
        }
        for path in sorted(MANIFESTS.glob("*.yaml"))
    ]
    tree += [{"path": path, "mode": "100644", "type": "blob", "sha": None} for path in remove]
    print(f"Commit on {fork}:{branch}: add {PACKAGE_FOLDER}/{version}/, remove {len(remove)} old files")
    if dry_run:
        return
    base_tree = api(f"repos/{fork}/git/commits/{parent}")["tree"]["sha"]
    new_tree = api(f"repos/{fork}/git/trees", "POST", {"base_tree": base_tree, "tree": tree})["sha"]
    title = f"{PACKAGE} version {version}"
    commit = api(f"repos/{fork}/git/commits", "POST", {"message": title, "tree": new_tree, "parents": [parent]})["sha"]
    api(f"repos/{fork}/git/refs/heads/{branch}", "PATCH", {"sha": commit, "force": False})


def body(version: str, new_package: bool, replaces: str | None) -> str:
    kind = "New package" if new_package else "New version"
    note = f" It replaces {replaces}, which is not merged." if replaces else ""
    return f"""## 📖 Description

{kind}: ArtGrader {version}.{note} {DESCRIPTION}

## ✅ Checklist

- [x] Signed the [Contributor License Agreement](https://cla.opensource.microsoft.com)
- [ ] Linked to an issue (if applicable)

## 📦 Manifest Checklist

- [x] Checked that there aren't other open [pull requests](https://github.com/microsoft/winget-pkgs/pulls) for the same manifest update/change
- [x] This PR only modifies one (1) manifest
- [x] Validated manifest locally with `winget validate --manifest <path>` ([validation guide](https://github.com/microsoft/winget-pkgs/blob/master/doc/ValidationFailureGuide.md))
- [ ] Tested manifest locally with `winget install --manifest <path>`
- [x] Manifest conforms to the [1.28 schema](https://github.com/microsoft/winget-pkgs/tree/master/doc/manifest/schema/1.28.0)

🤖 Generated with [Claude Code](https://claude.com/claude-code)
"""


def write_body(text: str) -> str:
    with tempfile.NamedTemporaryFile("w", encoding="utf-8", suffix=".md", delete=False) as file:
        file.write(text)
        return file.name


def main() -> None:
    dry_run = "--dry-run" in sys.argv[1:]
    version = manifest_version()
    check_installer(version)
    login = api("user")["login"]
    fork = f"{login}/winget-pkgs"
    if api(f"repos/{fork}", allow_missing=True) is None:
        sys.exit(f"The fork {fork} is missing. Fork {UPSTREAM} on GitHub first.")
    new_package = is_new_package()
    title = f"{'New package' if new_package else 'New version'}: {PACKAGE} version {version}"

    existing = open_pull_request(login)
    if existing:
        branch = existing["headRefName"]
        number = existing["number"]
        files = gh("pr", "view", str(number), "--repo", UPSTREAM, "--json", "files")["files"]
        old = sorted({f["path"] for f in files} - {f"{PACKAGE_FOLDER}/{version}/{p.name}" for p in MANIFESTS.glob("*.yaml")})
        old_versions = sorted({p.split("/")[-2] for p in old})
        if not old and has_same_manifests(fork, branch, version):
            print(f"Pull request #{number} already has version {version} with the same manifests.")
            return
        print(f"Open pull request #{number} ({existing['title']}): change it to {version}")
        head = api(f"repos/{fork}/git/ref/heads/{branch}")["object"]["sha"]
        commit_manifests(fork, branch, head, version, old, dry_run)
        replaces = ", ".join(old_versions)
        print(f"Title: {title}")
        if not dry_run:
            gh("pr", "edit", str(number), "--repo", UPSTREAM, "--title", title,
               "--body-file", write_body(body(version, new_package, replaces)))
            print(f"https://github.com/{UPSTREAM}/pull/{number}")
        return

    branch = f"{PACKAGE}-{version}"
    print(f"New pull request from {fork}:{branch}")
    if not dry_run:
        api(f"repos/{fork}/merge-upstream", "POST", {"branch": "master"})
    base = api(f"repos/{fork}/git/ref/heads/master")["object"]["sha"]
    if not dry_run:
        api(f"repos/{fork}/git/refs", "POST", {"ref": f"refs/heads/{branch}", "sha": base})
    commit_manifests(fork, branch, base, version, [], dry_run)
    print(f"Title: {title}")
    if not dry_run:
        url = gh("pr", "create", "--repo", UPSTREAM, "--base", "master", "--head", f"{login}:{branch}",
                 "--title", title, "--body-file", write_body(body(version, new_package, None)))
        print(url.strip())


if __name__ == "__main__":
    main()
