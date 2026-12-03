# Improved Selector

A BepInEx 5 plugin for Slots & Daggers that replaces the hard selection frames with a soft glow.

## Install

1. Install BepInEx 5 into the game folder.
2. Copy `ImprovedSelector.dll` into `BepInEx/plugins/ImprovedSelector/`.
3. Launch the game.

## Build

1. Create a `libs/` folder next to the `.csproj` and copy in the `Assembly-CSharp`, `UnityEngine` and `UnityEngine.CoreModule` DLLs from your game install. BepInEx comes from the `BepInEx.Core` NuGet package.
2. Run `dotnet build`, or `dotnet build -c Release` to create the Thunderstore package.
