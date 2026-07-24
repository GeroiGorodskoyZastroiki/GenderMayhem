# Changelog

## [Unreleased]

- Fixed CS0618 obsolete API warnings: replaced `FindObjectsByType<T>(FindObjectsSortMode)` with `FindObjectsByType<T>()`, `FindFirstObjectByType<T>()` with `FindAnyObjectByType<T>()`, `GetInstanceID()` with `GetEntityId()` in `AssetDatabase.GetAssetPath` call.
- Refactored `PlayerInputManager` to use generated `InputActions` C# class instead of direct `PlayerInput` component callbacks. Implements `InputActions.IPlayerActions` interface, manages `InputActions` lifecycle (create/enable/disable/dispose).