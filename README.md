# LIVING WORLD

A full-screen 2D autonomous world for Windows 11: pure black canvas, luminous white residents, expressive procedural gestures, autonomous goals, social behavior and persistent memory.

## Lightweight test build (recommended for quick testing)

1. Install the **.NET 8 Desktop Runtime (x64)** once: https://aka.ms/dotnet/8.0/windowsdesktop-runtime-win-x64.exe
2. Open the **Actions** tab in this repository.
3. Select the latest successful **Build LIVING WORLD** workflow run.
4. Download **LIVING-WORLD-Test-Light**, extract it and run `LivingWorld.exe`.

This is a small framework-dependent executable. It requires the Desktop Runtime, but not the .NET SDK, Visual Studio or a source build.

## Standalone build (no runtime installation)

Download **LIVING-WORLD-Windows-x64** from the same workflow run. It includes the .NET runtime and is substantially larger, but runs on a clean Windows 11 PC.

## Run from source

For development only, install the .NET 8 SDK and run `run.bat` or open `LivingWorld/LivingWorld.csproj` in Visual Studio.

## Controls

Press **Esc** or **Alt+F4** to close. There is no in-world HUD, pause button, control panel or game menu.

## Current behavior

Residents independently explore, rest, wave, think, point, stretch, shrug, play, dance, sleep and approach one another. Their needs and short memories influence the next action. State is saved automatically in `%LOCALAPPDATA%\LivingWorld\world.json`.

## Scope

This is a local autonomous behavior simulation, not sentience. Character acting is procedural and state-driven; no external AI service or phone app is required.
