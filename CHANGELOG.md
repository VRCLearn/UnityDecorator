# Changelog

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). Versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.1.1] - 2026-12-28

### Changed

- Require AnimationDecorator 1.1.1, HierarchyDecorator 2.4.0, InspectorDecorator 1.3.0 and ProjectDecorator 1.3.1 for the shared icon workflow.
- Include EditorIcons 1.0.0 and require VRCIcons 1.3.0 or later for VPM installs.

## [1.1.0] - 2026-12-17

### Changed

- Update the minimum VPM versions for the four bundled tools.

### Fixed

- Refresh the settings title and version when switching editor themes.
- Undo and redo Scene View MSAA changes and preference resets without affecting project quality settings.
- Open the UnityDecorator repository from the GitHub button on the suite preferences page.

## [1.0.0] - 2026-12-16

### Added

- Declare VRCIcons as a direct VPM dependency of UnityDecorator and include it in the combined repository.
- Install AnimationDecorator, HierarchyDecorator, InspectorDecorator and ProjectDecorator together through VPM.
- Provide shared language selection, settings navigation and manual update checks.
- Synchronize Scene View MSAA between the preferences page and Scene view toolbar for the Built-in Render Pipeline.
- Reset only UnityDecorator preferences from the page header or Tools menu.

[Unreleased]: https://github.com/VRCLearn/UnityDecorator/compare/1.1.0...HEAD
[1.1.0]: https://github.com/VRCLearn/UnityDecorator/compare/1.0.0...1.1.0
[1.0.0]: https://github.com/VRCLearn/UnityDecorator/releases/tag/1.0.0
