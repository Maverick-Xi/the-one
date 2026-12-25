@echo off
setlocal
cd /d "%~dp0"
set "compiler=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%compiler%" set "compiler=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%compiler%" /nologo /optimize+ /target:winexe /out:CodexSnow.exe CodexSnow.cs
if errorlevel 1 (
  pause
  exit /b 1
)
start "" CodexSnow.exe
