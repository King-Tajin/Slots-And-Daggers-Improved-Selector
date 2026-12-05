# Improved Selector

A BepInEx 5 plugin for Slots & Daggers that replaces the hard selection frames with a soft glow.

## Features

![Selector Glow Comparison](Images/comparison-v0.4.0.png)

The hard selection frame is replaced with a soft glow in these places:

- Slot wheels (bottom of comparison image)
- Power-up buttons
- Upgrade shop options
- Slot symbol inventory above the upgrade shop
- Modifier shop (top of comparison image)
- Progress screen icons
- The continue button
- The equipment selection screen at the start of a run
- The level select screen

## Install

1. Install BepInEx 5 into the game folder.
2. Copy `ImprovedSelector.dll` into `BepInEx/plugins/ImprovedSelector/`.
3. Launch the game.

## Build

1. Create a `libs/` folder next to the `.csproj` and copy in the `Assembly-CSharp`, `UnityEngine` and `UnityEngine.CoreModule` DLLs from your game install. BepInEx comes from the `BepInEx.Core` NuGet package.
2. Run `dotnet build -c Release`. The package is written to `dist/`.
