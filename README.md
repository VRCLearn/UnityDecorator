<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="Packages/com.vrclearn.unitydecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <strong>English</strong> &nbsp; · &nbsp; <a href="docs/README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="docs/README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="docs/README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="docs/README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="docs/assets/demos/en-US/overview.svg" width="100%" alt="UnityDecorator · Shared settings for four tools. Anti-aliasing for the Scene view."></h1>

<p align="center">
  <a href="https://vrclearn.github.io/UnityDecorator/"><img src="docs/assets/buttons/en-US/vpm.svg" alt="Install with VPM"></a>
  <a href="https://github.com/VRCLearn/UnityDecorator/releases/latest"><img src="docs/assets/buttons/en-US/download.svg" alt="Download .unitypackage"></a>
  <a href="#install-via-git"><img src="docs/assets/buttons/en-US/upm.svg" alt="Install via Git"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; Editor only &nbsp; · &nbsp; <a href="#installation">Installation</a> &nbsp; · &nbsp; <a href="#usage">User guide</a></p>

**Install with VPM** to get all four tools and VRCIcons together. Git and `.unitypackage` install only shared settings and Scene view MSAA.

## Features

### One language across the suite

Open **Tools → UnityDecorator → Settings** or **Preferences → UnityDecorator**. Choose a language at the top of the page to apply it to all installed Decorator tools.

<p align="center"><img src="docs/assets/demos/en-US/settings.svg" alt="One language across the suite"></p>

### Tool settings and updates

Select a tool in the list to open its preferences. The version appears beside its name. Click **Check for Updates** on the same row to check just that tool.

<p align="center"><img src="docs/assets/demos/en-US/updates.svg" alt="Check one tool for updates"></p>

### Scene view anti-aliasing

In the Built-in Render Pipeline, click **MSAA** in the Scene view or toggle **Scene View MSAA** under Language. The switch starts off and affects all Scene views. It leaves the Game view, project quality settings and scene assets unchanged.

<p align="center"><img src="docs/assets/demos/en-US/msaa.svg" alt="Scene view anti-aliasing"></p>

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

You can also install tools individually from the same repository. Each works on its own. See [package.json](Packages/com.vrclearn.unitydecorator/package.json) for the minimum versions installed by VPM.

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

## UnityDecorator Suite

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## License

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md) (`MIT OR Apache-2.0`). See [NOTICE.md](NOTICE.md) for the scope of the grant.
