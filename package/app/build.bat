@echo off
rem Builds VoiceMeeterThemes.exe with the C# compiler that comes with Windows (.NET Framework 4.8). No SDK needed.
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
"%CSC%" /nologo /target:winexe /optimize+ /out:"%~dp0..\VoiceMeeterThemes.exe" /win32icon:"%~dp0icon.ico" ^
  /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:Microsoft.VisualBasic.dll ^
  "%~dp0VoiceMeeterThemes.cs"
