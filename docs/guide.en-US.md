# Getting started

[UnityDecorator](../README.md)

## Installation

Requires **Unity 2022.3 or newer**. Install once per project. The tools run only in the Editor.

### VPM

**Using VCC or ALCOMD3?** [Add the VPM repository](https://vrclearn.github.io/UnityDecorator/), then install **UnityDecorator** in your project.

<details>
<summary><strong>Manual VPM repository URL</strong></summary>

Copy this URL into your package manager.

```text
https://vrclearn.github.io/UnityDecorator/index.json
```

</details>

You can also install tools individually from the same repository. Each works on its own. See [package.json](../Packages/com.vrclearn.unitydecorator/package.json) for the minimum versions installed by VPM.

### Install via Git

In Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/UnityDecorator/releases) to pin a version.

```text
https://github.com/VRCLearn/UnityDecorator.git?path=/Packages/com.vrclearn.unitydecorator
```

For a local checkout, choose **Add package from disk** and select `Packages/com.vrclearn.unitydecorator/package.json`.

<details>
<summary><strong>UnityPackage · direct download</strong></summary>

Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/UnityDecorator/releases/latest) and import it into Unity. The files appear under `Assets/VRCLearn/UnityDecorator`.

</details>

## Usage

If the button is hidden, enable **UnityDecorator** in the Scene view **Overlays** menu. MSAA uses the project sample count or requests 4× if disabled in the project. Actual samples depend on device support. Use one Scene view MSAA tool at a time.

### Reset preferences

The header’s **Restore Defaults** button and **Tools → UnityDecorator → Restore Default Settings** turn off MSAA without changing the shared language or individual tool settings. The MSAA preference is stored in

`UserSettings/UnityDecorator/UnityDecorator.Settings.asset`
