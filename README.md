# Zodiac Runner (Astrological Sign Runner 3D)

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Zodiac-Runner/)**

A 3D hyper-casual runner with an astrological/zodiac theme, built in Unity (product name "Astrological Sign Runner 3D"). Players steer their character along spline-based tracks, collect items, pass through gates and race to the finish across a series of levels.

## Gameplay / Features

- Spline-following runner movement with drag/mouse steering (`CharacterMovementController`, Dreamteck Splines)
- Collectibles, power-ups and gate interactions tracked by the UI manager
- Multiple numbered levels (scenes `1`–`10` and beyond) with a level loader
- Fantasy skyboxes, low-poly water, toony-colour shaders and particle effects
- Mobile hyper-casual GUI, audio manager and finish-line handling

## Tech Stack

- Unity 2022.3.11f1
- C#
- Dreamteck Splines
- AI Navigation package
- TextMesh Pro / uGUI

## Project Structure

- `Assets/Scripts/` — character input/movement, collectibles, UI and game managers
- `Assets/Scene/` and `Assets/Levels/` — level scenes and content
- `Assets/Zodiac Runner/`, `Assets/Model/`, `Assets/Prefab/` — themed art and prefabs
- `Packages/manifest.json` — package dependencies

## Getting Started

1. Clone this repository.
2. Open the project folder in Unity Hub using the Unity version listed above (or a compatible newer 2021/2022 LTS release).
3. Let Unity import the assets and resolve packages from `Packages/manifest.json`.
4. Open the main scene listed in the project structure and press Play in the Editor.
5. For a device build, switch the platform in Build Settings (Android is the primary target for these mobile projects) and build as usual.

## Notes

- No ad IDs were present in the original project files that were scrubbed for this repository; configure your own ad identifiers before publishing.
