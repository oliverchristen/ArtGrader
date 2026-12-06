#!/bin/bash
# Installs the newest ArtGrader on a Mac:
#   curl -fsSL https://oliverchristen.github.io/ArtGrader/install.sh | bash
# Downloads the package for this Mac (Apple chip or Intel) from the GitHub release and runs the install.sh in it, which
# puts ArtGrader into Applications in the home folder, adds it to the Dock and starts it.
set -euo pipefail

if [[ "$(uname)" != "Darwin" ]]; then
    echo "This script is for macOS. For Windows, see https://oliverchristen.github.io/ArtGrader/" >&2
    exit 1
fi

# A Terminal that runs under Rosetta reports x86_64 on an Apple chip; sysctl tells the real processor.
if [[ "$(uname -m)" == "arm64" || "$(sysctl -n hw.optional.arm64 2>/dev/null)" == "1" ]]; then
    rid="osx-arm64"
else
    rid="osx-x64"
fi

work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

echo "Downloading ArtGrader for $rid …"
curl -fL --progress-bar -o "$work/ArtGrader.zip" \
    "https://github.com/oliverchristen/ArtGrader/releases/latest/download/ArtGrader-$rid.zip"
ditto -x -k "$work/ArtGrader.zip" "$work"

bash "$work/ArtGrader-$rid/install.sh"
