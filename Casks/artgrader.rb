# Homebrew cask. This repository is its own tap:
#   brew tap oliverchristen/artgrader https://github.com/oliverchristen/ArtGrader
#   brew install --cask artgrader
# ArtGrader updates itself, so the cask always installs the newest release and needs no change for a release.
cask "artgrader" do
  arch arm: "arm64", intel: "x64"

  version :latest
  sha256 :no_check

  url "https://github.com/oliverchristen/ArtGrader/releases/latest/download/ArtGrader-osx-#{arch}.zip"
  name "ArtGrader"
  desc "AI second opinion for the assessment of student art works"
  homepage "https://oliverchristen.github.io/ArtGrader/"

  auto_updates true

  app "ArtGrader-osx-#{arch}/ArtGrader.app"

  # ArtGrader is not signed by Apple. As install.sh does: clear the quarantine and sign the program ad hoc, so that
  # macOS starts it.
  postflight do
    system_command "/usr/bin/xattr",
                   args: ["-dr", "com.apple.quarantine", "#{appdir}/ArtGrader.app"]
    system_command "/usr/bin/codesign",
                   args: ["--force", "--sign", "-", "#{appdir}/ArtGrader.app/Contents/Resources/app/ArtGrader"]
  end

  # Only `brew uninstall --zap` removes the data: assignments, photos, grades and the API key.
  zap trash: "~/Library/Application Support/ArtGrader"
end
