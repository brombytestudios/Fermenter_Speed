# Fermenter Speed

BepInEx plugin for Valheim: fermenters finish their brew faster, five times as fast by default.

## Features

- Divides the fermentation duration of every fermenter by a configurable factor (default 5).
- The factor is a setting from 1 (normal) to 100.
- Applied through a Harmony postfix on `Fermenter.Awake` with last priority, so other `Awake` patches run first.
- Works together with Path of Valheiman's fermentation bonus: PoV divides the duration again while it checks the status, and both effects apply.
- The factor applies to fermenters loaded after the change.
- If `Fermenter.Awake` is not found (different Valheim version), the plugin logs a warning and leaves fermenters unchanged.

## Requirements

- Valheim with BepInEx.
- Path of Valheiman is optional; no dependency.

## Installation

Put the DLL into `BepInEx/plugins/Fermenter_Speed/`.

Install on the server and on every player: the status is checked both when a player taps the barrel and by the barrel's owner.

## Configuration

`BepInEx/config/senfdeckel.fermenterspeed.cfg` (descriptions in the file are in German):

| Section | Setting | Default | Meaning |
|---|---|---|---|
| Fermenter | Speed factor | 5 | How much faster a barrel ferments (1 to 100) |

## Building

C# 5, compiled with `csc` from .NET Framework 4 via `Build-FermenterSpeed.ps1`. The script expects a local Valheim dedicated server with BepInEx next to the Tools folder; adjust the paths to build elsewhere.

## License

All rights reserved. The source is published for reading and reference; no permission is granted to copy, modify or redistribute it.
