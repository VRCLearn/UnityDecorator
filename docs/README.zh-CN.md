<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.unitydecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <strong>简体中文</strong> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/zh-CN/overview.svg" width="100%" alt="UnityDecorator · 四款工具，共用一套偏好设置 场景视图抗锯齿"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/UnityDecorator/"><img src="assets/buttons/zh-CN/vpm.svg" alt="通过 VPM 安装"></a>
  <a href="https://github.com/VRCLearn/UnityDecorator/releases/latest"><img src="assets/buttons/zh-CN/download.svg" alt="下载 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-CN/upm.svg" alt="通过 Git 安装"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 仅限编辑器 &nbsp; · &nbsp; <a href="#installation">安装</a> &nbsp; · &nbsp; <a href="#usage">使用指南</a></p>

**通过 VPM 安装**可一次装齐四款工具和 VRCIcons。Git 和 `.unitypackage` 仅安装共享设置与场景视图 MSAA。

## 主要功能

### 统一切换界面语言

打开 **Tools → UnityDecorator → Settings** 或 **Preferences → UnityDecorator**，在页面顶部选择语言，所有已安装的 Decorator 工具都会同步切换。

<p align="center"><img src="assets/demos/zh-CN/settings.svg" alt="统一切换界面语言"></p>

### 工具设置与更新

点击列表中的工具即可打开它的偏好设置。名称旁显示当前版本，点击同一行的「检查更新」即可单独检查这款工具。

<p align="center"><img src="assets/demos/zh-CN/updates.svg" alt="单独检查更新"></p>

### 场景视图抗锯齿

使用内置渲染管线时，点击场景视图中的 **MSAA**，也可在语言选项下方切换。默认关闭，所有场景视图共用同一开关。游戏视图、项目质量设置和场景资源均保持不变。

<p align="center"><img src="assets/demos/zh-CN/msaa.svg" alt="场景视图抗锯齿"></p>

<a id="installation" name="installation"></a>

## 安装

需要 **Unity 2022.3 或更高版本**。每个项目只安装一份，插件仅在编辑器中运行。

### VPM

**使用 VCC 或 ALCOMD3？** [添加 VPM 仓库](https://vrclearn.github.io/UnityDecorator/)，然后在项目中安装 **UnityDecorator**。

<details>
<summary><strong>手动添加 VPM 仓库</strong></summary>

将以下地址复制到包管理器中。

```text
https://vrclearn.github.io/UnityDecorator/index.json
```

</details>

也可以从同一仓库单独安装任意工具。各工具都能独立运行。VPM 依赖的最低版本见 [package.json](../Packages/com.vrclearn.unitydecorator/package.json)。

<a id="install-via-git" name="install-via-git"></a>

### 通过 Git 安装

在 Package Manager 中选择 **Add package from git URL**，输入下方地址。要固定版本，请在地址末尾加上 `#` 和[发行标签](https://github.com/VRCLearn/UnityDecorator/releases)。

```text
https://github.com/VRCLearn/UnityDecorator.git?path=/Packages/com.vrclearn.unitydecorator
```

如果已有本地源码，请选择 **Add package from disk**，然后选择 `Packages/com.vrclearn.unitydecorator/package.json`。

<details>
<summary><strong>直接下载 UnityPackage</strong></summary>

从[最新发行版](https://github.com/VRCLearn/UnityDecorator/releases/latest)下载 `.unitypackage` 并导入 Unity。文件位于 `Assets/VRCLearn/UnityDecorator`。

</details>

<a id="usage" name="usage"></a>

## 使用指南

若找不到按钮，在场景视图的 **Overlays** 菜单中启用 **UnityDecorator**。采样数沿用项目设置，项目未启用 MSAA 时请求 4×，实际值取决于设备支持。请勿同时启用多个场景视图 MSAA 工具。

### 恢复默认设置

点击页首的恢复默认设置按钮或选择 **Tools → UnityDecorator → Restore Default Settings** 会关闭 MSAA，保留共享语言与各工具设置。MSAA 设置保存在以下文件中。

`UserSettings/UnityDecorator/UnityDecorator.Settings.asset`

## UnityDecorator 套件

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 许可证

可选 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）。授权范围见 [NOTICE.md](../NOTICE.md)。
