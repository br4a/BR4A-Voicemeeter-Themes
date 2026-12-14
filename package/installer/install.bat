@echo off
rem Double-click to install the theme(s) in this folder. Runs install.ps1 without changing your PowerShell policy.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0install.ps1" %*
