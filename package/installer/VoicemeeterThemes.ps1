# VoiceMeeter Themes - all-in-one installer
# by br4a - https://github.com/br4a/BR4A-Voicemeeter-Themes
#
# What it does (after you pick a theme):
#   1. Closes Voicemeeter.
#   2. Creates a themed copy "<name>_vmchroma.exe" next to each Voicemeeter Standard/Banana/Potato .exe with the bundled
#      VoiceMeeter Chroma mod (unmodified official v0.3.1, GPL-3.0). The original .exe files are never modified.
#   3. Points every way of opening Voicemeeter to the themed copy: Start menu / Desktop / Startup shortcuts,
#      "Run" registry entries and scheduled tasks (so "Run on Windows startup" opens the themed version too).
#   4. Copies the themes to Documents\Voicemeeter\themes and sets the chosen theme in vmchroma.yaml.
#   5. Starts Voicemeeter again.
# When Voicemeeter itself gets updated, the window says so: press Apply once to rebuild the themed copy.
# "Uninstall" points everything back to the original Voicemeeter and removes every file this installer added.
# Your Voicemeeter settings (routing, EQ, gate, etc.) are never touched.
param(
    [string]$VoicemeeterDir = '',
    [string]$DocumentsPath = '',
    [string]$Theme = '',        # apply this theme without showing the window
    [switch]$Restore,           # uninstall: restore the original Voicemeeter without showing the window
    [switch]$NoStart,           # do not start Voicemeeter afterwards (testing)
    [string]$Demo = '',         # record a scripted demo (no changes made) as PNG frames into this folder
    [switch]$Elevated
)
$ErrorActionPreference = 'Stop'
$AppVersion  = '1.2.2'                                     # bump this with every release (tag v<AppVersion>)
$ReleaseRepo = 'br4a/BR4A-Voicemeeter-Themes'
$LogFile = Join-Path $env:TEMP 'VoicemeeterThemes_log.txt'
trap {
    # any unexpected error: write it to a log file and show it instead of closing silently
    $msg = "[$(Get-Date -Format s)] $($_.Exception.Message)`r`n$($_.InvocationInfo.PositionMessage)`r`n"
    try { Add-Content -LiteralPath $LogFile -Value $msg } catch {}
    try { Add-Type -AssemblyName System.Windows.Forms; [void][System.Windows.Forms.MessageBox]::Show("Something went wrong:`n`n$($_.Exception.Message)`n`nDetails saved to:`n$LogFile", 'VoiceMeeter Themes', 'OK', 'Error') } catch {}
    exit 1
}
$Root = Split-Path -Parent $PSScriptRoot                     # package root (contains themes\, vendor\vmchroma\)
if (-not $DocumentsPath) {
    # Use the SAME folder VoiceMeeter Chroma reads from: SHGetKnownFolderPath(FOLDERID_Documents).
    # [Environment]::GetFolderPath('MyDocuments') can differ from it when Documents is moved into OneDrive.
    try {
        if (-not ([System.Management.Automation.PSTypeName]'VmtKf').Type) {
            Add-Type -Namespace '' -Name 'VmtKf' -MemberDefinition '[DllImport("shell32.dll")] public static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] System.Guid id, uint flags, System.IntPtr token, out System.IntPtr path);' -ErrorAction Stop
        }
        [IntPtr]$p = [IntPtr]::Zero
        if ([VmtKf]::SHGetKnownFolderPath([Guid]'FDD39AD0-238F-46AF-ADB4-6C85480369C7', 0, [IntPtr]::Zero, [ref]$p) -eq 0) {
            $DocumentsPath = [Runtime.InteropServices.Marshal]::PtrToStringUni($p)
            [Runtime.InteropServices.Marshal]::FreeCoTaskMem($p)
        }
    } catch {}
    if (-not $DocumentsPath) { $DocumentsPath = [Environment]::GetFolderPath('MyDocuments') }
}   # resolved BEFORE elevating
$TargetDir = if ($VoicemeeterDir) { $VoicemeeterDir } else { 'C:\Program Files (x86)\VB\Voicemeeter' }

# ---------- elevation: only needed when the Voicemeeter folder is not writable (Program Files) ----------
function Test-Writable($dir) { try { $f = Join-Path $dir ".vmthemes_$PID"; [IO.File]::WriteAllText($f, 'x'); Remove-Item $f -Force; $true } catch { $false } }
$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $Demo -and -not $isAdmin -and -not $Elevated -and -not (Test-Writable $TargetDir)) {
    $argList = @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-WindowStyle', 'Hidden', '-File', "`"$PSCommandPath`"", '-Elevated', '-DocumentsPath', "`"$DocumentsPath`"")
    if ($VoicemeeterDir) { $argList += @('-VoicemeeterDir', "`"$VoicemeeterDir`"") }
    if ($Theme)   { $argList += @('-Theme', $Theme) }
    if ($Restore) { $argList += '-Restore' }
    try { Start-Process powershell -Verb RunAs -ArgumentList $argList } catch {}
    exit
}

Add-Type -AssemblyName System.Windows.Forms, System.Drawing
[System.Windows.Forms.Application]::EnableVisualStyles()
function Show-Msg($text, $icon = 'Information') { [void][System.Windows.Forms.MessageBox]::Show($text, 'VoiceMeeter Themes', 'OK', $icon) }

# files downloaded from the internet carry a "blocked" mark; clear it so the bundled tools run silently
try { Get-ChildItem -LiteralPath $Root -Recurse -File | Unblock-File } catch {}

# ---------- locate Voicemeeter ----------
if (-not $VoicemeeterDir) {
    $VoicemeeterDir = 'C:\Program Files (x86)\VB\Voicemeeter'
    if (-not (Test-Path $VoicemeeterDir)) {
        $u = Get-ItemProperty HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*, HKLM:\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\* -ErrorAction SilentlyContinue |
             Where-Object { $_.DisplayName -like 'VB:Voicemeeter*' -or $_.DisplayName -like 'Voicemeeter*' } | Select-Object -First 1
        if ($u -and $u.InstallLocation) { $VoicemeeterDir = $u.InstallLocation.Trim('"') }
        elseif ($u -and $u.UninstallString) { $VoicemeeterDir = Split-Path ($u.UninstallString.Trim('"') -replace '"', '') }
    }
}
$Exes = [ordered]@{   # exe -> (edition, bits)
    'voicemeeter8x64.exe'    = @('potato', 64); 'voicemeeter8.exe'    = @('potato', 32)
    'voicemeeterpro_x64.exe' = @('banana', 64); 'voicemeeterpro.exe'  = @('banana', 32)
    'voicemeeter_x64.exe'    = @('standard', 64); 'voicemeeter.exe'   = @('standard', 32)
}
$found = @($Exes.Keys | Where-Object { Test-Path -LiteralPath (Join-Path $VoicemeeterDir $_) })
if ($found.Count -eq 0) { Show-Msg "Voicemeeter was not found in:`n$VoicemeeterDir`n`nInstall Voicemeeter first (vb-audio.com)." 'Error'; exit 1 }
$editions = @($found | ForEach-Object { $Exes[$_][0] } | Select-Object -Unique)

$Vendor   = Join-Path $Root 'vendor\vmchroma'
$ThemesIn = Join-Path $Root 'themes'
$Thumbs   = Join-Path $PSScriptRoot 'thumbs'
$VmDocs   = Join-Path $DocumentsPath 'Voicemeeter'
$CfgPath  = Join-Path $VmDocs 'vmchroma.yaml'
$Manifest = Join-Path $VmDocs 'voicemeeter-themes.txt'   # what this installer added (used by Uninstall)
$Themes   = @(Get-ChildItem -LiteralPath $ThemesIn -Directory | Where-Object { Test-Path (Join-Path $_.FullName 'colors.yaml') } | Sort-Object Name)
$Order    = 'inferno','crimson_night','ronin','midnight_ocean','toxic','synthwave','gold_rush','arctic','sakura','amethyst','ember','mono','catppuccin_mocha'
$Themes   = @($Themes | Sort-Object { $i = [array]::IndexOf($Order, $_.Name); if ($i -lt 0) { 99 } else { $i } })

# ---------- actions ----------
function Get-RunningVm {
    Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.Path -and $_.Path.StartsWith($VoicemeeterDir, 'OrdinalIgnoreCase') -and
        ($Exes.Keys -contains ([IO.Path]::GetFileName($_.Path) -replace '_vmchroma', '')) }
}
function Stop-Vm {
    $r = @(Get-RunningVm); $paths = @($r | ForEach-Object { ([IO.Path]::GetFileName($_.Path) -replace '_vmchroma', '') } | Select-Object -Unique)
    $r | Stop-Process -Force -ErrorAction SilentlyContinue
    if ($r) { $r | Wait-Process -Timeout 10 -ErrorAction SilentlyContinue; Start-Sleep -Milliseconds 800 }   # wait until Voicemeeter has really closed
    return $paths
}
function Start-Vm($names, [switch]$Original) {
    if ($NoStart) { return }
    if (-not $names -or $names.Count -eq 0) { $names = @($found | Select-Object -First 1) }
    foreach ($n in $names) {
        $chroma = $n -replace '\.exe$', '_vmchroma.exe'
        if (-not $Original -and (Test-Path -LiteralPath (Join-Path $VoicemeeterDir $chroma))) { $n = $chroma }
        $exePath = Join-Path $VoicemeeterDir $n
        # never start Voicemeeter as admin: when this installer is elevated, launch it through Explorer so it runs
        # as the normal user (an elevated Voicemeeter breaks the app-name lookup in VoiceMeeter Chroma)
        if ($isAdmin -or $Elevated) { Start-Process -FilePath "$env:WINDIR\explorer.exe" -ArgumentList "`"$exePath`"" }
        else { Start-Process -FilePath $exePath -WorkingDirectory $VoicemeeterDir }
    }
}
function Set-ThemeInConfig($name) {
    New-Item -ItemType Directory -Force -Path $VmDocs | Out-Null
    if (-not (Test-Path -LiteralPath $CfgPath)) { Copy-Item (Join-Path $Vendor 'vmchroma.yaml') $CfgPath; Add-Manifest 'config:created' }
    else { Copy-Item -LiteralPath $CfgPath "$CfgPath.bak" -Force }
    $text = [Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes($CfgPath)).TrimStart([char]0xFEFF)
    $nl = if ($text -match "`r`n") { "`r`n" } else { "`n" }
    $lines = $text -split "`r?`n"; $inTheme = $false
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match '^theme:\s*$') { $inTheme = $true; continue }
        if ($inTheme -and $lines[$i] -match '^\S') { $inTheme = $false }
        if ($inTheme -and $lines[$i] -match '^(\s+)(banana|potato|default|standard):') { $lines[$i] = "$($Matches[1])$($Matches[2]): $name" }
    }
    # Voicemeeter Standard reads the key "default:" (the shipped file only has "standard:", which it ignores)
    if (-not ($lines | Where-Object { $_ -match '^\s+default:' })) {
        for ($i = 0; $i -lt $lines.Count; $i++) { if ($lines[$i] -match '^theme:\s*$') { $lines = @($lines[0..$i]) + @("  default: $name") + @($lines[($i + 1)..($lines.Count - 1)]); break } }
    }
    [IO.File]::WriteAllText($CfgPath, ($lines -join $nl), (New-Object Text.UTF8Encoding($false)))
}
$script:Report = { param($pct, $text) }          # progress callback; the window replaces it with a progress bar
function Copy-Locked($src, $dst) {
    # the same file is already there: nothing to do (also when Voicemeeter still holds it open)
    try { if ((Test-Path -LiteralPath $dst) -and (Get-FileHash -LiteralPath $src).Hash -eq (Get-FileHash -LiteralPath $dst).Hash) { return } } catch {}
    for ($i = 0; $i -lt 20; $i++) {
        try { Copy-Item -LiteralPath $src $dst -Force; return }
        catch { Start-Sleep -Milliseconds 500 }   # still in use for a moment after closing Voicemeeter
    }
    Copy-Item -LiteralPath $src $dst -Force
}
function Install-Patch {
    # Voicemeeter checks its own original .exe, so it is NEVER modified. Like the official VoiceMeeter Chroma
    # patcher, a patched copy "<name>_vmchroma.exe" is created next to it, and the shortcuts are pointed at it.
    [void](Restore-LegacyBackups)
    foreach ($d in 'vmchroma32.dll', 'vmchroma64.dll') { Copy-Locked (Join-Path $Vendor $d) (Join-Path $VoicemeeterDir $d) }
    $i = 0
    foreach ($exe in $found) {
        & $script:Report (15 + [int](45 * $i / $found.Count)) "Installing VoiceMeeter Chroma ($($i + 1)/$($found.Count))..."; $i++
        $src = Join-Path $VoicemeeterDir $exe; $dst = $src -replace '\.exe$', '_vmchroma.exe'; $bits = $Exes[$exe][1]
        $p = Start-Process -FilePath (Join-Path $Vendor "addimport$bits.exe") -ArgumentList "vmchroma$bits.dll", "`"$src`"", "`"$dst`"" -Wait -PassThru -WindowStyle Hidden
        if ($p.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $dst)) { throw "Patching $exe failed (addimport exit code $($p.ExitCode))." }
    }
    & $script:Report 62 'Updating Voicemeeter shortcuts...'; [void](Set-Launchers $true)
}
function Restore-LegacyBackups {
    # earlier versions of this installer patched the exe in place and kept "<name>.exe.original"; put those back
    $n = 0
    foreach ($exe in $Exes.Keys) {
        $target = Join-Path $VoicemeeterDir $exe; $orig = "$target.original"
        if (Test-Path -LiteralPath $orig) { Copy-Item -LiteralPath $orig $target -Force; Remove-Item -LiteralPath $orig -Force; $n++ }
    }
    return $n
}
$LinkDirs = @("$env:ProgramData\Microsoft\Windows\Start Menu\Programs", [Environment]::GetFolderPath('StartMenu'),
              [Environment]::GetFolderPath('Desktop'), [Environment]::GetFolderPath('CommonDesktopDirectory'))   # recursive: includes Startup
$RunKeys  = @('HKCU:\Software\Microsoft\Windows\CurrentVersion\Run', 'HKLM:\Software\Microsoft\Windows\CurrentVersion\Run',
              'HKLM:\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run')
$ExeRx    = '(?i)\\(voicemeeter8x64|voicemeeter8|voicemeeterpro_x64|voicemeeterpro|voicemeeter_x64|voicemeeter)(_vmchroma)?\.exe'
function Convert-VmCommand([string]$cmd, [bool]$toChroma) {
    # rewrites a command line / path that starts Voicemeeter (Standard, Banana or Potato); returns $null when it is not one
    if (-not $cmd -or $cmd.IndexOf($VoicemeeterDir.TrimEnd('\'), [StringComparison]::OrdinalIgnoreCase) -lt 0 -or $cmd -notmatch $ExeRx) { return $null }
    $suffix = if ($toChroma) { '_vmchroma' } else { '' }
    return [regex]::Replace($cmd, $ExeRx, { param($m) "\$($m.Groups[1].Value)$suffix.exe" })
}
function Set-Launchers([bool]$toChroma) {
    # point every way of opening Voicemeeter to the themed copy (or back to the original):
    # Start menu, Desktop and Startup shortcuts, "Run at startup" registry entries and scheduled tasks
    $sh = New-Object -ComObject WScript.Shell; $n = 0
    foreach ($dir in ($LinkDirs | Where-Object { $_ -and (Test-Path $_) })) {
        foreach ($lnk in Get-ChildItem -LiteralPath $dir -Recurse -Filter *.lnk -ErrorAction SilentlyContinue) {
            if ($lnk.BaseName -like '*VMChroma*') { continue }                      # leave the mod's own shortcuts alone
            try { $s = $sh.CreateShortcut($lnk.FullName); $new = Convert-VmCommand $s.TargetPath $toChroma
                  if ($new -and $new -ne $s.TargetPath) { $s.TargetPath = $new; $s.WorkingDirectory = $VoicemeeterDir; $s.Save(); $n++ } } catch {}
        }
    }
    foreach ($key in $RunKeys) {
        $props = Get-ItemProperty -LiteralPath $key -ErrorAction SilentlyContinue; if (-not $props) { continue }
        foreach ($pr in $props.PSObject.Properties) {
            if ($pr.Name -like 'PS*') { continue }
            $new = Convert-VmCommand "$($pr.Value)" $toChroma
            if ($new -and $new -ne "$($pr.Value)") { try { Set-ItemProperty -LiteralPath $key -Name $pr.Name -Value $new; $n++ } catch {} }
        }
    }
    foreach ($task in @(Get-ScheduledTask -ErrorAction SilentlyContinue)) {
        $changed = $false
        foreach ($a in @($task.Actions)) {
            if (-not ($a.PSObject.Properties.Name -contains 'Execute')) { continue }
            $new = Convert-VmCommand $a.Execute $toChroma
            if ($new -and $new -ne $a.Execute) { $a.Execute = $new; $changed = $true }
        }
        if ($changed) { try { [void](Set-ScheduledTask -TaskName $task.TaskName -TaskPath $task.TaskPath -Action $task.Actions); $n++ } catch {} }
    }
    return $n
}
function Get-OutdatedCopies {
    # a themed copy is outdated when Voicemeeter was updated after it was made (newer file or other version)
    @($found | Where-Object {
        $o = Get-Item -LiteralPath (Join-Path $VoicemeeterDir $_)
        $c = Get-Item -LiteralPath (Join-Path $VoicemeeterDir ($_ -replace '\.exe$', '_vmchroma.exe')) -ErrorAction SilentlyContinue
        $c -and (($o.LastWriteTimeUtc -gt $c.LastWriteTimeUtc) -or ($o.VersionInfo.FileVersion -ne $c.VersionInfo.FileVersion))
    })
}
function Get-CurrentTheme {
    if (-not (Test-Path -LiteralPath $CfgPath)) { return $null }
    $inTheme = $false
    foreach ($l in ([IO.File]::ReadAllText($CfgPath) -split "`r?`n")) {
        if ($l -match '^theme:\s*$') { $inTheme = $true; continue }
        if ($inTheme -and $l -match '^\S') { break }
        if ($inTheme -and $l -match '^\s+(banana|potato|default):\s*(\S+)') { return $Matches[2] }
    }
    return $null
}
function Add-Manifest($line) {
    New-Item -ItemType Directory -Force -Path $VmDocs | Out-Null
    $have = if (Test-Path -LiteralPath $Manifest) { @(Get-Content -LiteralPath $Manifest) } else { @() }
    if ($have -notcontains $line) { Add-Content -LiteralPath $Manifest -Value $line }
}
function Test-OfficialChroma {
    # VoiceMeeter Chroma installed on its own (its "VMChroma" shortcuts exist): then its files must stay
    foreach ($dir in ($LinkDirs | Where-Object { $_ -and (Test-Path $_) })) {
        foreach ($lnk in Get-ChildItem -LiteralPath $dir -Recurse -Filter '*VMChroma*.lnk' -ErrorAction SilentlyContinue) {
            try { if ((New-Object -ComObject WScript.Shell).CreateShortcut($lnk.FullName).TargetPath.StartsWith($VoicemeeterDir.TrimEnd(''), 'OrdinalIgnoreCase')) { return $true } } catch {}
        }
    }
    return $false
}
function Restore-Original {
    # full uninstall: everything opens the original Voicemeeter again and the files this installer added are removed
    $n = Restore-LegacyBackups
    $n += Set-Launchers $false
    if (-not (Test-OfficialChroma)) {
        foreach ($exe in $Exes.Keys) {
            $c = Join-Path $VoicemeeterDir ($exe -replace '\.exe$', '_vmchroma.exe')
            if (Test-Path -LiteralPath $c) { Remove-Item -LiteralPath $c -Force; $n++ }
        }
        # the dlls are still needed by any other *_vmchroma.exe (e.g. Voicemeeter Standard patched by hand)
        if (-not (Get-ChildItem -LiteralPath $VoicemeeterDir -Filter '*_vmchroma.exe' -ErrorAction SilentlyContinue)) {
            foreach ($d in 'vmchroma32.dll', 'vmchroma64.dll') { $f = Join-Path $VoicemeeterDir $d; if (Test-Path -LiteralPath $f) { Remove-Item -LiteralPath $f -Force; $n++ } }
        }
    }
    if (Test-Path -LiteralPath $Manifest) {
        $m = @(Get-Content -LiteralPath $Manifest)
        # only the ready themes are removed; your own themes (older versions listed them here too) always stay
        foreach ($t in ($m | Where-Object { $_ -like 'theme:*' -and ($Order -contains ($_ -replace '^theme:', '')) })) {
            $dir = Join-Path (Join-Path $VmDocs 'themes') ($t -replace '^theme:', '')
            if ($dir -and (Test-Path -LiteralPath $dir)) { Remove-Item -LiteralPath $dir -Recurse -Force; $n++ }
        }
        $td = Join-Path $VmDocs 'themes'; if ((Test-Path -LiteralPath $td) -and -not (Get-ChildItem -LiteralPath $td -Force)) { Remove-Item -LiteralPath $td -Force }
        if (($m -contains 'config:created') -and -not (Test-OfficialChroma)) { Remove-Item -LiteralPath $CfgPath, "$CfgPath.bak" -Force -ErrorAction SilentlyContinue }
        Remove-Item -LiteralPath $Manifest -Force
    }
    return $n
}

function Invoke-Apply($name) {
    & $script:Report 5 'Closing Voicemeeter...';  $wasRunning = Stop-Vm
    Install-Patch
    & $script:Report 70 'Copying themes...'
    New-Item -ItemType Directory -Force -Path (Join-Path $VmDocs 'themes') | Out-Null
    foreach ($t in $Themes) {
        Copy-Item -LiteralPath $t.FullName -Destination (Join-Path $VmDocs 'themes') -Recurse -Force
        $th = Join-Path $Thumbs "$($t.Name).jpg"                              # keep the picture for the "My themes" list
        if (Test-Path -LiteralPath $th) { Copy-Item -LiteralPath $th (Join-Path (Join-Path (Join-Path $VmDocs 'themes') $t.Name) 'preview.jpg') -Force }
        if ($Order -contains $t.Name) { Add-Manifest "theme:$($t.Name)" }    # your own themes stay after Uninstall
    }
    & $script:Report 85 'Saving your choice...';  Set-ThemeInConfig $name
    & $script:Report 92 'Starting Voicemeeter...'; Start-Vm $wasRunning
    & $script:Report 100 'Done!'
}

# ---------- unattended mode ----------
if ($Restore) { $w = Stop-Vm; $n = Restore-Original; Start-Vm $w -Original; Write-Output "Uninstalled ($n change(s))."; exit 0 }
if ($Theme) {
    $mine = Join-Path (Join-Path (Join-Path $VmDocs 'themes') $Theme) 'colors.yaml'   # a theme added in the app (My themes)
    if (-not ($Themes | Where-Object Name -eq $Theme) -and -not (Test-Path -LiteralPath $mine)) { Write-Error "Unknown theme '$Theme'."; exit 1 }
    Invoke-Apply $Theme; Write-Output "Applied $Theme."; exit 0
}

# ---------- window ----------
$bg = [Drawing.Color]::FromArgb(14, 14, 18); $card = [Drawing.Color]::FromArgb(26, 26, 32); $accent = [Drawing.Color]::FromArgb(255, 26, 60)
$form = New-Object Windows.Forms.Form
$form.Text = 'VoiceMeeter Themes  -  by br4a'; $form.BackColor = $bg; $form.ForeColor = [Drawing.Color]::White
$form.StartPosition = 'CenterScreen'; $form.FormBorderStyle = 'FixedSingle'; $form.MaximizeBox = $false
$form.ClientSize = New-Object Drawing.Size(1010, 690); $form.Font = New-Object Drawing.Font('Segoe UI', 10)

$title = New-Object Windows.Forms.Label; $title.Text = 'Pick a theme'; $title.Font = New-Object Drawing.Font('Segoe UI Semibold', 17)
$title.Location = '22,14'; $title.AutoSize = $true; $form.Controls.Add($title)
$sub = New-Object Windows.Forms.Label; $sub.ForeColor = [Drawing.Color]::FromArgb(150, 150, 160); $sub.AutoSize = $true; $sub.Location = '24,52'
$sub.Text = "Found: Voicemeeter " + (($editions | ForEach-Object { (Get-Culture).TextInfo.ToTitleCase($_) }) -join ' + ') + "   |   Your Voicemeeter settings are not changed."
$form.Controls.Add($sub)

$flow = New-Object Windows.Forms.FlowLayoutPanel; $flow.Location = '14,82'; $flow.Size = '982,520'; $flow.AutoScroll = $true; $flow.BackColor = $bg
$form.Controls.Add($flow)
$script:selected = $null; $cards = @{}
foreach ($t in $Themes) {
    $pn = New-Object Windows.Forms.Panel; $pn.Size = '300,216'; $pn.Margin = '8,8,8,8'; $pn.BackColor = $card; $pn.Cursor = 'Hand'; $pn.Tag = $t.Name; $pn.Padding = '3,3,3,3'
    $pb = New-Object Windows.Forms.PictureBox; $pb.Size = '294,178'; $pb.Location = '3,3'; $pb.SizeMode = 'Zoom'; $pb.Tag = $t.Name; $pb.Cursor = 'Hand'
    $img = Join-Path $Thumbs "$($t.Name).jpg"; if (Test-Path $img) { $pb.Image = [Drawing.Image]::FromFile($img) }
    $lb = New-Object Windows.Forms.Label; $lb.Text = (Get-Culture).TextInfo.ToTitleCase(($t.Name -replace '_', ' ')); $lb.Location = '8,186'; $lb.AutoSize = $true
    $lb.Font = New-Object Drawing.Font('Segoe UI Semibold', 11); $lb.Tag = $t.Name; $lb.Cursor = 'Hand'
    $pn.Controls.AddRange(@($pb, $lb)); $flow.Controls.Add($pn); $cards[$t.Name] = $pn
    $pick = { param($s, $e) $script:selected = $s.Tag; foreach ($c in $cards.Values) { $c.BackColor = if ($c.Tag -eq $script:selected) { $accent } else { $card } }; $btnApply.Enabled = $true; $btnApply.Text = "Apply  $((Get-Culture).TextInfo.ToTitleCase(($script:selected -replace '_',' ')))" }
    $pn.Add_Click($pick); $pb.Add_Click($pick); $lb.Add_Click($pick); $script:PickAction = $pick
}
if ($Themes.Count -eq 1) { $form.Add_Shown({ & $script:PickAction $cards[$Themes[0].Name] $null }) }   # a single custom theme: pre-select it
else { $script:curTheme = Get-CurrentTheme; if ($script:curTheme -and $cards.ContainsKey($script:curTheme)) { $form.Add_Shown({ & $script:PickAction $cards[$script:curTheme] $null; $flow.ScrollControlIntoView($cards[$script:curTheme]) }) } }
$Outdated = @(Get-OutdatedCopies)

# ---------- update check: GitHub latest release vs $AppVersion -> yellow bar in the window + Windows notification ----------
$updBar = New-Object Windows.Forms.Panel; $updBar.Location = '560,14'; $updBar.Size = '436,56'; $updBar.BackColor = [Drawing.Color]::FromArgb(58, 48, 10); $updBar.Visible = $false
$updText = New-Object Windows.Forms.Label; $updText.Location = '12,8'; $updText.Size = '270,40'; $updText.ForeColor = [Drawing.Color]::FromArgb(255, 214, 102); $updText.Font = New-Object Drawing.Font('Segoe UI Semibold', 9.5)
$updBtn = New-Object Windows.Forms.Button; $updBtn.Text = 'Download update'; $updBtn.Location = '290,11'; $updBtn.Size = '136,34'; $updBtn.FlatStyle = 'Flat'
$updBtn.BackColor = [Drawing.Color]::FromArgb(255, 196, 0); $updBtn.ForeColor = [Drawing.Color]::Black; $updBtn.FlatAppearance.BorderSize = 0; $updBtn.Cursor = 'Hand'
$updBar.Controls.AddRange(@($updText, $updBtn)); $form.Controls.Add($updBar); $updBar.BringToFront()
function Show-Toast($title, $text) {
    try {
        [void][Windows.UI.Notifications.ToastNotificationManager, Windows.UI.Notifications, ContentType = WindowsRuntime]
        $xml = [Windows.UI.Notifications.ToastNotificationManager]::GetTemplateContent([Windows.UI.Notifications.ToastTemplateType]::ToastText02)
        $n = $xml.GetElementsByTagName('text'); [void]$n.Item(0).AppendChild($xml.CreateTextNode($title)); [void]$n.Item(1).AppendChild($xml.CreateTextNode($text))
        $app = '{1AC14E77-02E7-4E5D-B744-2EB1AE5198B7}\WindowsPowerShell\v1.0\powershell.exe'
        [Windows.UI.Notifications.ToastNotificationManager]::CreateToastNotifier($app).Show([Windows.UI.Notifications.ToastNotification]::new($xml))
    } catch {}
}
$form.Add_Shown({
    try {
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        $rel = Invoke-RestMethod -Uri "https://api.github.com/repos/$ReleaseRepo/releases/latest" -TimeoutSec 5 -Headers @{ 'User-Agent' = 'VoiceMeeterThemes-Installer' }
        $latest = [version](($rel.tag_name -replace '^[vV]', '') -replace '[^0-9.].*$', '')
        if ($latest -gt [version]$AppVersion) {
            $script:UpdateUrl = $rel.html_url
            $updText.Text = "New version v$latest is available!`nYou have v$AppVersion."
            $updBar.Visible = $true
            Show-Toast 'VoiceMeeter Themes update' "Version v$latest is out. Open the installer and click Download update."
        }
    } catch {}   # offline, rate-limited or private repo: just skip
})
$updBtn.Add_Click({ if ($script:UpdateUrl) { Start-Process $script:UpdateUrl } })

$status = New-Object Windows.Forms.Label; $status.Location = '24,622'; $status.Size = '560,40'; $status.ForeColor = [Drawing.Color]::FromArgb(160, 160, 170)
$status.Text = 'Voicemeeter will restart for a few seconds when you apply a theme.'; $form.Controls.Add($status)
if ($Outdated.Count -gt 0) {   # Voicemeeter was updated after the themed copy was made
    $status.ForeColor = [Drawing.Color]::FromArgb(255, 214, 102)
    $status.Text = "Voicemeeter was updated. Press Apply once to update your theme for the new version."
    $form.Add_Shown({ Show-Toast 'VoiceMeeter Themes' 'Voicemeeter was updated. Press Apply once to update your theme.' })
}

# progress bar: a thin red line that fills up while the theme is applied
$bar = New-Object Windows.Forms.Panel; $bar.Location = '24,608'; $bar.Size = '968,5'; $bar.BackColor = [Drawing.Color]::FromArgb(40, 40, 48); $bar.Visible = $false
$fill = New-Object Windows.Forms.Panel; $fill.Location = '0,0'; $fill.Size = '0,5'; $fill.BackColor = $accent; $bar.Controls.Add($fill); $form.Controls.Add($bar)
$script:Report = {
    param($pct, $text)
    $bar.Visible = $true; $status.ForeColor = [Drawing.Color]::White; $status.Text = $text
    $target = [int]($bar.Width * [Math]::Min(100, $pct) / 100)
    while ($fill.Width -lt $target) {                              # animate smoothly to the new position
        $fill.Width = [Math]::Min($target, $fill.Width + [Math]::Max(4, [int](($target - $fill.Width) / 6)))
        $form.Refresh(); [Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 12
    }
    $form.Refresh(); [Windows.Forms.Application]::DoEvents()
}

$btnRestore = New-Object Windows.Forms.Button; $btnRestore.Text = 'Uninstall'; $btnRestore.Location = '594,620'; $btnRestore.Size = '220,44'
$btnRestore.FlatStyle = 'Flat'; $btnRestore.ForeColor = [Drawing.Color]::FromArgb(200, 200, 205); $btnRestore.FlatAppearance.BorderColor = [Drawing.Color]::FromArgb(70, 70, 80)
$btnRestore.Enabled = (Test-Path -LiteralPath $Manifest) -or @($found | Where-Object { (Test-Path -LiteralPath (Join-Path $VoicemeeterDir "$_.original")) -or (Test-Path -LiteralPath (Join-Path $VoicemeeterDir ($_ -replace '\.exe$', '_vmchroma.exe'))) }).Count -gt 0
$form.Controls.Add($btnRestore)

$btnApply = New-Object Windows.Forms.Button; $btnApply.Text = 'Pick a theme'; $btnApply.Enabled = $false; $btnApply.Location = '826,620'; $btnApply.Size = '166,44'
$btnApply.FlatStyle = 'Flat'; $btnApply.BackColor = $accent; $btnApply.ForeColor = [Drawing.Color]::White; $btnApply.FlatAppearance.BorderSize = 0
$btnApply.Font = New-Object Drawing.Font('Segoe UI Semibold', 10.5); $form.Controls.Add($btnApply)

$btnApply.Add_Click({
    if (-not $script:selected) { return }
    $form.UseWaitCursor = $true; $btnApply.Enabled = $false; $btnRestore.Enabled = $false
    try {
        $fill.Width = 0
        Invoke-Apply $script:selected
        $status.ForeColor = [Drawing.Color]::FromArgb(120, 230, 140)
        $status.Text = "Done! $((Get-Culture).TextInfo.ToTitleCase(($script:selected -replace '_',' '))) is on. Pick another theme any time."
        $btnRestore.Enabled = $true
    } catch {
        $bar.Visible = $false; $status.ForeColor = [Drawing.Color]::FromArgb(255, 120, 120)
        $status.Text = 'Something went wrong. Nothing else was changed.'
        Show-Msg ("Could not apply the theme:`n`n" + $_.Exception.Message + "`n`nIf your antivirus blocked it, allow this folder and try again.") 'Error'
    } finally { $form.UseWaitCursor = $false; $btnApply.Enabled = $true }
})
$btnRestore.Add_Click({
    $q = [System.Windows.Forms.MessageBox]::Show("Uninstall VoiceMeeter Themes?`n`nVoicemeeter goes back to its normal look and every file this installer added is removed.`nYour Voicemeeter settings are not changed.", 'VoiceMeeter Themes', 'YesNo', 'Question')
    if ($q -ne 'Yes') { return }
    $form.UseWaitCursor = $true
    try {
        $wasRunning = Stop-Vm; $n = Restore-Original; Start-Vm $wasRunning -Original
        $status.Text = "Uninstalled. Voicemeeter is back to normal. Run Install.bat again any time."; $btnRestore.Enabled = $false
    } catch { Show-Msg ("Could not restore:`n`n" + $_.Exception.Message) 'Error' } finally { $form.UseWaitCursor = $false }
})
if ($Demo) {
    # ---------- scripted demo for the README GIF: nothing on the PC is changed ----------
    New-Item -ItemType Directory -Force -Path $Demo | Out-Null
    $script:fi = 0; $script:cx = 900; $script:cy = 150
    $csv = Join-Path $Demo 'cursor.csv'; Set-Content -LiteralPath $csv 'frame,x,y,click'
    function Save-Frame([int]$click = 0) {
        [Windows.Forms.Application]::DoEvents(); $form.Refresh()
        $ncX = [int](($form.Width - $form.ClientSize.Width) / 2); $ncY = $form.Height - $form.ClientSize.Height - $ncX
        $bmp = New-Object Drawing.Bitmap($form.Width, $form.Height)
        $form.DrawToBitmap($bmp, (New-Object Drawing.Rectangle(0, 0, $form.Width, $form.Height)))
        $bmp.Save((Join-Path $Demo ('f{0:D4}.png' -f $script:fi)), [Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
        Add-Content -LiteralPath $csv ("{0},{1},{2},{3}" -f $script:fi, ($script:cx + $ncX), ($script:cy + $ncY), $click); $script:fi++
    }
    function Get-Ease($t) { if ($t -lt 0.5) { 2 * $t * $t } else { 1 - [Math]::Pow(-2 * $t + 2, 2) / 2 } }
    function Move-Cursor($x, $y, $n) { $sx = $script:cx; $sy = $script:cy; for ($i = 1; $i -le $n; $i++) { $e = Get-Ease ($i / $n); $script:cx = [int]($sx + ($x - $sx) * $e); $script:cy = [int]($sy + ($y - $sy) * $e); Save-Frame } }
    function Move-Scroll($y, $n) { $s = - $flow.AutoScrollPosition.Y; for ($i = 1; $i -le $n; $i++) { $e = Get-Ease ($i / $n); $flow.AutoScrollPosition = New-Object Drawing.Point(0, [int]($s + ($y - $s) * $e)); Save-Frame } }
    function Get-CardCenter($name) { $c = $cards[$name]; @(($flow.Left + $c.Left + [int]($c.Width / 2)), ($flow.Top + $c.Top + [int]($c.Height / 2) - 10)) }
    $demoTimer = New-Object Windows.Forms.Timer; $demoTimer.Interval = 400
    $demoTimer.Add_Tick({
        $demoTimer.Stop()
        $pickName = 'synthwave'; if (-not $cards.ContainsKey($pickName)) { $pickName = ($cards.Keys | Select-Object -First 1) }
        1..8 | ForEach-Object { Save-Frame }
        Move-Cursor 500 360 10
        $maxY = $flow.DisplayRectangle.Height - $flow.ClientSize.Height
        Move-Scroll $maxY 32; 1..5 | ForEach-Object { Save-Frame }
        Move-Scroll 0 26; 1..3 | ForEach-Object { Save-Frame }
        $c = Get-CardCenter $pickName; Move-Cursor $c[0] $c[1] 14
        Save-Frame 1; & $script:PickAction $cards[$pickName] $null; 1..6 | ForEach-Object { Save-Frame }
        Move-Cursor ($btnApply.Left + 83) ($btnApply.Top + 22) 14; Save-Frame 1
        $btnApply.Enabled = $false; $bar.Visible = $true; $fill.Width = 0; $status.ForeColor = [Drawing.Color]::White
        foreach ($st in @(@(10, 'Closing Voicemeeter...'), @(30, 'Installing VoiceMeeter Chroma (1/4)...'), @(48, 'Installing VoiceMeeter Chroma (3/4)...'),
                          @(62, 'Updating Voicemeeter shortcuts...'), @(76, 'Copying themes...'), @(88, 'Saving your choice...'), @(96, 'Starting Voicemeeter...'), @(100, 'Done!'))) {
            $status.Text = $st[1]; $target = [int]($bar.Width * $st[0] / 100)
            while ($fill.Width -lt $target) { $fill.Width = [Math]::Min($target, $fill.Width + [Math]::Max(8, [int](($target - $fill.Width) / 3))); Save-Frame }
            Save-Frame; Save-Frame
        }
        $status.ForeColor = [Drawing.Color]::FromArgb(120, 230, 140)
        $status.Text = "Done! $((Get-Culture).TextInfo.ToTitleCase(($pickName -replace '_',' '))) is on. Pick another theme any time."
        1..18 | ForEach-Object { Save-Frame }
        Set-Content -LiteralPath (Join-Path $Demo 'picked.txt') $pickName
        $form.Close()
    })
    $form.Add_Shown({ $demoTimer.Start() })
}
[void]$form.ShowDialog()
