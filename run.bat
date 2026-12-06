@echo off
setlocal
cd /d "%~dp0"
if exist "%~dp0LivingWorld.exe" (
  start "" "%~dp0LivingWorld.exe"
  exit /b 0
)
if exist "%~dp0publish\LivingWorld.exe" (
  start "" "%~dp0publish\LivingWorld.exe"
  exit /b 0
)
echo.
echo LIVING WORLD executable was not found.
echo Download the latest Windows build artifact from:
echo https://github.com/MillerWhite/AI-Companion/actions
echo Open the latest successful "Build LIVING WORLD" run,
echo download "LIVING-WORLD-Windows-x64", extract it,
echo and place this run.bat beside LivingWorld.exe.
echo.
echo This build is self-contained and does not require .NET.
echo.
pause
