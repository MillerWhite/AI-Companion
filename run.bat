@echo off
setlocal
cd /d "%~dp0"
if not exist "%~dp0LivingWorld-Web\index.html" (
  echo LIVING WORLD browser app was not found.
  pause
  exit /b 1
)
start "" "%~dp0LivingWorld-Web\index.html"
exit /b 0
