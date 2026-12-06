# LIVING WORLD

A borderless-feeling, full-screen 2D autonomous world for Windows 11: pure black canvas, four luminous white stick-figure residents, expressive procedural gestures, autonomous goals, simple needs, social behavior and persistent memory.

## Run
- Windows 11
- .NET 8 SDK
- Open `LivingWorld/LivingWorld.csproj` in Visual Studio, or run `run.bat`.
- Press **Esc** or **Alt+F4** to close. There is no in-world HUD, pause button, control panel or game menu.

## Current behavior
Residents independently explore, rest, wave, think, point, stretch, shrug, play, dance, sleep and approach one another. Their needs and short memories influence the next action. State is saved automatically in `%LOCALAPPDATA%\LivingWorld\world.json`.

## Scope and honesty
This is a local autonomous behavior simulation, not sentience. Character acting is procedural and state-driven; no external AI service or phone app is required.

## Build
`dotnet publish LivingWorld/LivingWorld.csproj -c Release -r win-x64 --self-contained true`
