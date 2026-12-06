# LIVING WORLD — Browser Edition

A local, offline-first browser animation sandbox for Windows. The current prototype focuses on one large, featureless white stick figure on a black stage with a visible floor and four permanent props: a ball, cube, chair and table.

## Run locally

1. Download the repository (Code → Download ZIP) and extract it.
2. Double-click `run.bat`.
3. The browser opens `LivingWorld-Web/index.html`.

No .NET, SDK, server, external library, internet connection or account is required. The page uses local Canvas rendering and browser storage only. It can also be opened directly by double-clicking `LivingWorld-Web/index.html`.

## Interaction

- The character acts autonomously: walking, running, jumping, waving, dancing, stretching, resting and investigating objects.
- Move the mouse around the stage to attract its attention.
- Click near the character to make it hop; click farther away to make it run toward the pointer.
- Position and a small amount of state are saved in browser storage when available.

## Project direction

One character only. No face, HUD, menus or game interface. The character is designed to be prominent on screen. This is an early browser prototype: movement and object physics are procedural approximations and will be refined through testing and feedback. It is not sentient and does not use a cloud AI service.
