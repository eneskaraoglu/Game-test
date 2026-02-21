# Repository Guidelines

## Project Structure & Module Organization
This repository is a Unity project (Unity `6000.3.9f1`).

- `Assets/`: game content and source-of-truth project files.
- `Assets/Scenes/`: playable scenes (currently `SampleScene.unity`).
- `Assets/Settings/`: render pipeline and template assets.
- `Packages/manifest.json`: package dependencies (Input System, URP, Test Framework, 2D toolchain).
- `ProjectSettings/`: editor and project configuration.
- `Library/`, `Temp/`, `Logs/`: generated local artifacts; do not edit manually.

When adding gameplay code, place scripts under `Assets/Scripts/<Feature>/` (create if missing), and keep related prefabs/assets near their feature folder.

## Build, Test, and Development Commands
Use Unity Editor for day-to-day iteration, or Unity CLI for CI/automation.

```powershell
# Open project in Unity Hub/editor
Unity.exe -projectPath .

# Run Edit Mode tests (XML output for CI)
Unity.exe -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults Logs\editmode-tests.xml -quit

# Run Play Mode tests
Unity.exe -batchmode -nographics -projectPath . -runTests -testPlatform PlayMode -testResults Logs\playmode-tests.xml -quit
```

Use the Unity Test Framework package already listed in `Packages/manifest.json`.

## Coding Style & Naming Conventions
- C# style: 4-space indentation, UTF-8, one public type per file.
- Naming: `PascalCase` for classes/methods/properties, `camelCase` for locals/parameters, `_camelCase` for private serialized fields.
- Keep MonoBehaviour scripts focused; move reusable logic into plain C# classes where possible.
- Keep `.meta` files committed alongside moved/renamed assets to preserve references.

## Testing Guidelines
- Place tests under `Assets/Tests/EditMode/` and `Assets/Tests/PlayMode/`.
- Name test files `FeatureNameTests.cs`; name test methods `MethodName_Condition_ExpectedResult`.
- Add tests for new gameplay logic and bug fixes before merging.

## Commit & Pull Request Guidelines
Git history is not available in this workspace snapshot, so use this convention consistently:
- Commit format: `type(scope): short summary` (example: `feat(input): add jump buffering`).
- Keep commits small and focused; include scene/prefab changes with related code.
- PRs should include: purpose, key changes, test evidence (Edit/Play mode results), and screenshots/GIFs for visual changes.

## Security & Configuration Tips
- Do not commit secrets, local paths, or machine-specific settings.
- Prefer changes in `ProjectSettings/` and `Packages/manifest.json` only when intentionally updating project behavior or dependencies.
