# Homebrew cask. This repository is its own tap:
#   brew tap oliverchristen/artgrader https://github.com/oliverchristen/ArtGrader
#   brew install --cask artgrader
# After a release, the job packages in .github/workflows/build.yml sets the version and the SHA-256 values
# (build/update-packages.py). Installations that exist update themselves.
cask "artgrader" do
  arch arm: "arm64", intel: "x64"

  version "1.1.0"
  sha256 arm:   "83650c1d646c135cf30fa551d0815969feb4ebbbd46079f67b35110594188f91",
         intel: "47f0e89bf639ac452dafd526e64c1d034796c4ba6e46e53bfdcb9c95a6a85686"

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
