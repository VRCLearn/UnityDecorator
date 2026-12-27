# 使用指南

[UnityDecorator](README.zh-CN.md)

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
