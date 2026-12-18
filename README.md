# UnityDecorator

<a href="https://github.com/VRCLearn/UnityDecorator"><img src="https://raw.githubusercontent.com/VRCLearn/UnityDecorator/main/Packages/com.vrclearn.unitydecorator/Documentation~/UnityDecorator.svg" align="right" width="84" height="60" alt="UnityDecorator"></a>

[![Latest release](https://img.shields.io/github/v/release/VRCLearn/UnityDecorator?color=63738a)](https://github.com/VRCLearn/UnityDecorator/releases/latest)
![Unity 2022.3 or newer](https://img.shields.io/badge/Unity-2022.3%2B-555555)
[![MIT or Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-555555)](LICENSE.md)
[![Install via VPM](https://img.shields.io/badge/VPM-Install-63738a)](https://vrclearn.github.io/UnityDecorator/)

Bring the UnityDecorator suite together with shared preferences, update checks, Scene view MSAA and one-click VPM installation.

## Features

- Install all four tools and VRCIcons together through VPM.
- Choose a shared language and check for updates for each installed tool.
- Toggle Scene view anti-aliasing in the Built-in Render Pipeline.

## Requirements

Unity **2022.3 or newer**. UnityDecorator runs only in the Unity Editor. Install one copy per project.

## Installation

### VPM

Open the [VPM repository](https://vrclearn.github.io/UnityDecorator/), add it to VCC or ALCOMD3, then install **UnityDecorator**. To add the repository manually, use `https://vrclearn.github.io/UnityDecorator/index.json`.

VPM installs the following packages automatically.

| Package | Minimum version |
| --- | --- |
| AnimationDecorator | 1.1.0 |
| HierarchyDecorator | 2.3.0 |
| InspectorDecorator | 1.2.0 |
| ProjectDecorator | 1.3.0 |
| VRCIcons | 1.0.0 |

You can also install individual tools from the same repository. Each works independently of UnityDecorator.

### Unity Package Manager

In Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/UnityDecorator/releases) to pin a version.

```text
https://github.com/VRCLearn/UnityDecorator.git?path=/Packages/com.vrclearn.unitydecorator
```

For a local checkout, choose **Add package from disk** and select `Packages/com.vrclearn.unitydecorator/package.json`.

### UnityPackage

Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/UnityDecorator/releases/latest) and import it into Unity. The files appear under `Assets/VRCLearn/UnityDecorator`.

**UPM and UnityPackage** do not install VPM dependencies. These methods install the shared settings page and Scene view MSAA. Install each additional tool separately.

## Getting Started

Open **Tools → UnityDecorator → Settings** or select **UnityDecorator** in Preferences.

Select an installed tool to open its preferences, or use **Check for Updates** to check its version.

## Usage

### Shared settings

Choose **Language** on the UnityDecorator preferences page to change the language across the suite. Use **Check for Updates** beside an installed tool to look for a newer release.

### Scene View anti-aliasing

Toggle **Scene View MSAA** below **Language** on the UnityDecorator preferences page or click **MSAA** on the Scene view overlay. If the overlay is hidden, enable UnityDecorator in the Scene view Overlays menu.

The switch is off by default and shared across Scene views. The Built-in Render Pipeline uses the project MSAA sample count, requesting 4× when project MSAA is off. Actual samples depend on device support. Project quality settings, Game view and scene assets are unchanged. Use only one Scene view MSAA tool at a time.

## Preferences and Data

The Scene view MSAA preference is stored in `UserSettings/UnityDecorator/UnityDecorator.Settings.asset`. **Restore Defaults** in the page header or **Tools → UnityDecorator → Restore Default Settings** turns off Scene View MSAA and leaves the shared language and all four tools unchanged.

## UnityDecorator Suite

| Package | Purpose |
| --- | --- |
| **[UnityDecorator](https://github.com/VRCLearn/UnityDecorator)** | Suite installation, shared preferences and Scene view MSAA |
| [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) | Animator layers, state labels and node colors |
| [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) | Hierarchy controls, bookmarks and tree guides |
| [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) | Component tools, bookmarks and Play Mode edits |
| [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) | Folder colors, icons and navigation |

[VRCIcons](https://github.com/VRCLearn/VRCIcons) is a companion icon library for VRChat and Modular Avatar.

## License

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md). See [LICENSE.md](LICENSE.md) for the license declaration and [NOTICE.md](NOTICE.md) for the scope of the grant.
