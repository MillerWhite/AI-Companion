@echo off
cd /d "%~dp0"
dotnet run --project LivingWorld\LivingWorld.csproj
if errorlevel 1 pause
