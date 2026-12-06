# LIVING WORLD

A full-screen 2D autonomous world for Windows 11: pure black canvas, luminous white residents, expressive procedural gestures, autonomous goals, social behavior and persistent memory.

## Run without installing .NET

1. Open the **Actions** tab in this repository.
2. Select the latest successful **Build LIVING WORLD** workflow run.
3. Download the **LIVING-WORLD-Windows-x64** artifact and extract it.
4. Run `LivingWorld.exe`.

The published executable is self-contained. .NET SDK/runtime installation is not required.

## Run from source

For development only, install the .NET 8 SDK and run `run.bat` or open `LivingWorld/LivingWorld.csproj` in Visual Studio.

## Controls

Press **Esc** or **Alt+F4** to close. There is no in-world HUD, pause button, control panel or game menu.

## Current behavior

Residents independently explore, rest, wave, think, point, stretch, shrug, play, dance, sleep and approach one another. Their needs and short memories influence the next action. State is saved automatically in `%LOCALAPPDATA%\LivingWorld\world.json`.

## Scope

This is a local autonomous behavior simulation, not sentience. Character acting is procedural and state-driven; no external AI service or phone app is required.
