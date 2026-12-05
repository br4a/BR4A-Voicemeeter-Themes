@echo off
rem VoiceMeeter Themes by br4a - opens the app (VoiceMeeterThemes.exe). Falls back to the PowerShell window if the app is missing.
if exist "%~dp0VoiceMeeterThemes.exe" (start "" "%~dp0VoiceMeeterThemes.exe" & exit /b)
start "" powershell -NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File "%~dp0installer\VoicemeeterThemes.ps1"
