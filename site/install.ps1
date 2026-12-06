# Installs the newest ArtGrader on Windows for the current user, without administrator rights:
#   irm https://oliverchristen.github.io/ArtGrader/install.ps1 | iex
# Puts ArtGrader into %LOCALAPPDATA%\Programs\ArtGrader, where it can update itself, adds it to the Start menu and to
# Settings > Apps (for the removal), and starts it. The data stays in %LOCALAPPDATA%\ArtGrader.
# This file stays ASCII: Windows PowerShell 5.1 can read the download in a different encoding.

function Install-ArtGrader {
    # Set here and not for the whole window: with "irm | iex" the script runs in the window of the teacher.
    $ErrorActionPreference = 'Stop'
    # Without this, Invoke-WebRequest in Windows PowerShell 5.1 is very slow.
    $ProgressPreference = 'SilentlyContinue'
    if (-not [Environment]::Is64BitOperatingSystem) {
        throw 'ArtGrader needs a 64-bit Windows.'
    }

    $target = Join-Path $env:LOCALAPPDATA 'Programs\ArtGrader'
    $menu = [Environment]::GetFolderPath('Programs')
    $exe = Join-Path $target 'ArtGrader.exe'
    $shortcut = Join-Path $menu 'ArtGrader.lnk'

    $running = Get-Process -Name 'ArtGrader' -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe }
    if ($running) {
        throw 'ArtGrader is running. Quit it with the button at the top right in ArtGrader, then run the command again.'
    }

    $work = Join-Path ([IO.Path]::GetTempPath()) ('ArtGrader-' + [guid]::NewGuid())
    New-Item -ItemType Directory -Path $work | Out-Null
    try {
        Write-Host 'Downloading ArtGrader ...'
        $zip = Join-Path $work 'ArtGrader.zip'
        Invoke-WebRequest -UseBasicParsing -OutFile $zip `
            -Uri 'https://github.com/oliverchristen/ArtGrader/releases/latest/download/ArtGrader-win-x64.zip'
        Expand-Archive -Path $zip -DestinationPath (Join-Path $work 'app')

        Write-Host "Installing to $target ..."
        New-Item -ItemType Directory -Path (Split-Path $target) -Force | Out-Null
        if (Test-Path $target) {
            Remove-Item -LiteralPath $target -Recurse -Force
        }
        Move-Item -LiteralPath (Join-Path $work 'app') -Destination $target
    }
    finally {
        Remove-Item -LiteralPath $work -Recurse -Force -ErrorAction SilentlyContinue
    }

    try {
        New-Item -ItemType Directory -Path $menu -Force | Out-Null
        $link = (New-Object -ComObject WScript.Shell).CreateShortcut($shortcut)
        $link.TargetPath = $exe
        $link.WorkingDirectory = $target
        $link.IconLocation = "$exe,0"
        $link.Description = 'ArtGrader'
        $link.Save()
    }
    catch {
        Write-Warning "Could not add ArtGrader to the Start menu. Start it with $exe"
    }

    $key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\ArtGrader'
    # A user name can contain an apostrophe (O'Brien); in a single-quoted string it must be doubled.
    $quotedTarget = $target.Replace("'", "''")
    $quotedShortcut = $shortcut.Replace("'", "''")
    $remove = "Remove-Item -LiteralPath '$quotedTarget' -Recurse -Force; Remove-Item -LiteralPath '$quotedShortcut' -Force -ErrorAction SilentlyContinue; Remove-Item -LiteralPath '$key' -Recurse -Force"
    New-Item -Path $key -Force | Out-Null
    Set-ItemProperty -Path $key -Name DisplayName -Value 'ArtGrader'
    Set-ItemProperty -Path $key -Name Publisher -Value 'ArtGrader'
    Set-ItemProperty -Path $key -Name DisplayIcon -Value $exe
    Set-ItemProperty -Path $key -Name InstallLocation -Value $target
    Set-ItemProperty -Path $key -Name URLInfoAbout -Value 'https://oliverchristen.github.io/ArtGrader/'
    Set-ItemProperty -Path $key -Name UninstallString -Value "powershell.exe -NoProfile -Command `"$remove`""
    Set-ItemProperty -Path $key -Name NoModify -Value 1 -Type DWord
    Set-ItemProperty -Path $key -Name NoRepair -Value 1 -Type DWord

    Write-Host ''
    Write-Host 'ArtGrader is installed. Start it later from the Start menu.'
    Write-Host 'To quit, use the button at the top right in ArtGrader.'
    Write-Host 'Your assignments and settings stay in %LOCALAPPDATA%\ArtGrader.'
    # The tests in CI start ArtGrader themselves, without a browser.
    if (-not $env:ARTGRADER_NO_START) {
        Start-Process -FilePath $exe -WorkingDirectory $target
    }
}

Install-ArtGrader
