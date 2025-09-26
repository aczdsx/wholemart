# Repository Guidelines

## Project Structure & Module Organization
WholeMart is a Unity mobile project. Gameplay scenes, scripts, and prefabs live under `Assets/_Project` (notably `Scripts/Managers`, `Scripts/UI`, and `0. Scenes`). Shared libraries reside in `Assets/Core` and `Assets/CookApps`, addressable groups under `Assets/AddressableAssetsData`, and project setup lives in `ProjectSettings/` and `Packages/`.

## Build, Test, and Development Commands
Open with the Unity version recorded in `ProjectSettings/ProjectVersion.txt` or via `Unity -projectPath "$PWD"`. Use `Unity -projectPath "$PWD" -executeMethod CookApps.BuildPipeline.PerformBuild` for automated content builds. fastlane scripts (`fastlane/Fastfile`) wrap platform packaging; e.g., `bundle exec fastlane android beta` expects the latest Unity export.

## Coding Style & Naming Conventions
Code uses four-space indentation, same-line braces, and PascalCase for types and public APIs. Keep serialized private fields camelCase with `[SerializeField]` like `Assets/_Project/Scripts/EntrySceneController.cs`. Prefer UniTask-based async flows, isolate editor utilities inside `Scripts/Editor`, and format with Rider or Visual Studio before committing.

## Testing Guidelines
Author EditMode utilities and PlayMode integration checks via the Unity Test Framework. Place exploratory harnesses in `Assets/_Project/Scripts/Test`, and name formal suites `<Feature>Tests` for clarity. Run PlayMode automation with `Unity -projectPath "$PWD" -runTests -testPlatform PlayMode -resultsFile Logs/playmode-results.xml` and review coverage around state machines and spec serialization.

## Commit & Pull Request Guidelines
Reuse the short action-first commit style already in history (`popup level clear 추가`). Keep summaries under 50 characters, optionally in Korean, and call out the subsystem first. PRs should describe intent, list test results, link tracking tasks, and attach UI captures or addressable notes so reviewers can rebuild assets.

## Release & Configuration Notes
Addressable catalogs must be rebuilt after adding prefabs or sprites (`Window > Asset Management > Addressables > Build > Build Player Content`). Maintain Firebase/AppLovin credentials through Unity settings rather than editing `.asset` files. fastlane relies on `ca-bm-wm3d.keystore` at the repo root; rotate passwords through the shared secret store when onboarding.
