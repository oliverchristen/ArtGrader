# Homebrew cask. This repository is its own tap:
#   brew tap oliverchristen/artgrader https://github.com/oliverchristen/ArtGrader
#   brew install --cask artgrader
# After a release, the job packages in .github/workflows/build.yml sets the version and the SHA-256 values
# (build/update-packages.py). Installations that exist update themselves.
cask "artgrader" do
  arch arm: "arm64", intel: "x64"

  version "1.1.2"
  sha256 arm:   "2740286f4b86d7bd56ffbeb15b308518ff9c442f425ae43393eb81684e34321f",
         intel: "2831cc64aece20f00d8df38837f0d2266083f2064324e0c1484f44c7b6207965"

  url "https://github.com/oliverchristen/ArtGrader/releases/download/v#{version}/ArtGrader-osx-#{arch}.zip"
  name "ArtGrader"
  desc "AI second opinion for the assessment of student art works"
  homepage "https://oliverchristen.github.io/ArtGrader/"

  livecheck do
    url :url
    strategy :github_latest
  end

  auto_updates true
  depends_on :macos

  app "ArtGrader-osx-#{arch}/ArtGrader.app"

  # ArtGrader is not signed by Apple. As install.sh does: clear the quarantine and sign the program ad hoc, so that
  # macOS starts it.
  postflight_steps do
    run "/usr/bin/xattr", args: ["-dr", "com.apple.quarantine", "{{appdir}}/ArtGrader.app"]
    run "/usr/bin/codesign",
        args: ["--force", "--sign", "-", "{{appdir}}/ArtGrader.app/Contents/Resources/app/ArtGrader"]
  end

  # Only `brew uninstall --zap` removes the data: assignments, photos, grades and the API key.
  zap trash: "~/Library/Application Support/ArtGrader"
end
