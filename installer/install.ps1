# Voicemeeter Chroma Themes - installer
# Copies the theme folder(s) next to this script into Documents\Voicemeeter\themes
# and sets the chosen theme for Banana and Potato in vmchroma.yaml.
param(
    [string]$DocumentsPath = [Environment]::GetFolderPath('MyDocuments'),  # handles OneDrive-redirected Documents
    [string]$Theme = '',
    [switch]$NoRestart
)
$ErrorActionPreference = 'Stop'
$Host.UI.RawUI.WindowTitle = 'Voicemeeter Chroma Themes - Installer'

function Write-Step($msg) { Write-Host "  > $msg" -ForegroundColor Cyan }
function Write-Ok($msg)   { Write-Host "  OK  $msg" -ForegroundColor Green }
function Write-Bad($msg)  { Write-Host "  !!  $msg" -ForegroundColor Red }
function Finish($code) { Write-Host ''; Write-Host '  Press any key to close...' -ForegroundColor DarkGray; try { $null = [Console]::ReadKey($true) } catch {}; exit $code }

Write-Host ''
Write-Host '  Voicemeeter Chroma Themes - Installer' -ForegroundColor White
Write-Host '  by Bara''a (br4a)  |  github.com/br4a/voicemeeter-chroma-themes' -ForegroundColor DarkGray
Write-Host ''

# 1. Locate Voicemeeter Chroma config
$vmDir   = Join-Path $DocumentsPath 'Voicemeeter'
$cfgPath = Join-Path $vmDir 'vmchroma.yaml'
$themesDir = Join-Path $vmDir 'themes'
if (-not (Test-Path -LiteralPath $cfgPath)) {
    Write-Bad "Could not find $cfgPath"
    Write-Host '      Install the VoiceMeeter Chroma mod first: https://github.com/emkaix/voicemeeter-chroma' -ForegroundColor Yellow
    Finish 1
}
Write-Ok "Found VoiceMeeter Chroma config: $cfgPath"

# 2. Find theme folders shipped next to this script (either ./<theme> or ./themes/<theme>)
$here = $PSScriptRoot
$candidates = @(Get-ChildItem -LiteralPath $here -Directory) + @(if (Test-Path (Join-Path $here 'themes')) { Get-ChildItem (Join-Path $here 'themes') -Directory })
$available = @($candidates | Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName 'colors.yaml') } | Sort-Object Name)
if ($available.Count -eq 0) { Write-Bad 'No theme folder found next to this installer. Extract the whole zip first.'; Finish 1 }

# 3. Choose a theme
if ($Theme) {
    $chosen = $available | Where-Object Name -eq $Theme | Select-Object -First 1
    if (-not $chosen) { Write-Bad "Theme '$Theme' is not in this package."; Finish 1 }
} elseif ($available.Count -eq 1) {
    $chosen = $available[0]
} else {
    Write-Host '  Choose a theme:' -ForegroundColor White
    for ($i = 0; $i -lt $available.Count; $i++) { Write-Host ("   {0,2}. {1}" -f ($i + 1), $available[$i].Name) }
    do { $pick = Read-Host '  Number' } until ($pick -match '^\d+$' -and [int]$pick -ge 1 -and [int]$pick -le $available.Count)
    $chosen = $available[[int]$pick - 1]
}
Write-Ok "Theme: $($chosen.Name)"

# 4. Copy theme files (all themes in the package, so switching later is easy)
New-Item -ItemType Directory -Force -Path $themesDir | Out-Null
foreach ($t in $available) { Copy-Item -LiteralPath $t.FullName -Destination $themesDir -Recurse -Force }
Write-Ok "Copied $($available.Count) theme(s) to $themesDir"

# 5. Update vmchroma.yaml: only the banana/potato lines inside the top-level 'theme:' block
$bytes = [IO.File]::ReadAllBytes($cfgPath)
$text = [Text.Encoding]::UTF8.GetString($bytes).TrimStart([char]0xFEFF)
Copy-Item -LiteralPath $cfgPath -Destination "$cfgPath.bak" -Force
$nl = if ($text -match "`r`n") { "`r`n" } else { "`n" }
$lines = $text -split "`r?`n"
$inTheme = $false; $set = @{ banana = $false; potato = $false }
for ($i = 0; $i -lt $lines.Count; $i++) {
    $l = $lines[$i]
    if ($l -match '^theme:\s*$') { $inTheme = $true; continue }
    if ($inTheme -and $l -match '^\S') { $inTheme = $false }          # next top-level key ends the block
    if ($inTheme -and $l -match '^(\s+)(banana|potato):') {
        $lines[$i] = "$($Matches[1])$($Matches[2]): $($chosen.Name)"; $set[$Matches[2]] = $true
    }
}
if (-not ($set.banana -or $set.potato)) { Write-Bad "Could not find the 'theme:' section in vmchroma.yaml. Set it by hand (see README)."; Finish 1 }
[IO.File]::WriteAllText($cfgPath, ($lines -join $nl), (New-Object Text.UTF8Encoding($false)))
Write-Ok ("Set theme for: " + (($set.Keys | Where-Object { $set[$_] }) -join ', ') + "  (backup: vmchroma.yaml.bak)")

# 6. Restart Voicemeeter Chroma if it is running
if (-not $NoRestart) {
    $running = Get-Process | Where-Object { $_.Name -like 'voicemeeter*_vmchroma' }
    if ($running) {
        $exe = $running[0].Path
        Write-Step 'Restarting Voicemeeter to apply the theme (audio stops for a few seconds)...'
        $running | Stop-Process -Force; Start-Sleep -Seconds 2; Start-Process $exe
        Write-Ok 'Voicemeeter restarted.'
    } else {
        Write-Step 'Start Voicemeeter from the Start menu entry that ends with "VMChroma" to see the theme.'
    }
}
Write-Host ''
Write-Host "  Done! Enjoy $($chosen.Name)." -ForegroundColor Green
Finish 0
