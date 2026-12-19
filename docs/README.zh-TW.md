<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.unitydecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <strong>繁體中文</strong>
</p>

<h1 align="center"><img src="assets/demos/zh-TW/overview.svg" width="100%" alt="UnityDecorator · 四款工具，共用一組偏好設定 場景檢視反鋸齒"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/UnityDecorator/"><img src="assets/buttons/zh-TW/vpm.svg" alt="透過 VPM 安裝"></a>
  <a href="https://github.com/VRCLearn/UnityDecorator/releases/latest"><img src="assets/buttons/zh-TW/download.svg" alt="下載 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-TW/upm.svg" alt="透過 Git 安裝"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 僅限編輯器 &nbsp; · &nbsp; <a href="#installation">安裝</a> &nbsp; · &nbsp; <a href="#usage">使用指南</a></p>

**透過 VPM 安裝**即可一次安裝四款工具和 VRCIcons。Git 和 `.unitypackage` 僅安裝共用設定與場景檢視 MSAA。

## 主要功能

### 統一切換介面語言

開啟 **Tools → UnityDecorator → Settings** 或 **Preferences → UnityDecorator**，在頁面頂端選擇語言，所有已安裝的 Decorator 工具都會同步切換。

<p align="center"><img src="assets/demos/zh-TW/settings.svg" alt="統一切換介面語言"></p>

### 工具設定與更新

點選清單中的工具即可開啟其偏好設定。名稱旁會顯示目前版本，點選同一列的「檢查更新」即可單獨檢查這款工具。

<p align="center"><img src="assets/demos/zh-TW/updates.svg" alt="單獨檢查更新"></p>

### 場景檢視反鋸齒

使用內建渲染管線時，點選場景檢視中的 **MSAA**，也可在語言選項下方切換。預設關閉，所有場景檢視共用同一開關。遊戲檢視、專案品質設定和場景資源均維持原狀。

<p align="center"><img src="assets/demos/zh-TW/msaa.svg" alt="場景檢視反鋸齒"></p>

<a id="installation" name="installation"></a>

## 安裝

需要 **Unity 2022.3 或更高版本**。每個專案只安裝一份，外掛程式僅在編輯器中執行。

### VPM

**使用 VCC 或 ALCOMD3？** [新增 VPM 套件庫](https://vrclearn.github.io/UnityDecorator/)，然後在專案中安裝 **UnityDecorator**。

<details>
<summary><strong>手動新增 VPM 套件庫</strong></summary>

將以下網址貼到套件管理員中。

```text
https://vrclearn.github.io/UnityDecorator/index.json
```

</details>

也可從同一套件庫個別安裝任一工具。各工具都能獨立運作。VPM 相依套件的最低版本請見 [package.json](../Packages/com.vrclearn.unitydecorator/package.json)。

<a id="install-via-git" name="install-via-git"></a>

### 透過 Git 安裝

在 Package Manager 中選擇 **Add package from git URL**，輸入下方網址。要固定版本，請在網址末尾加上 `#` 和[發行標籤](https://github.com/VRCLearn/UnityDecorator/releases)。

```text
https://github.com/VRCLearn/UnityDecorator.git?path=/Packages/com.vrclearn.unitydecorator
```

如果已有本機原始碼，請選擇 **Add package from disk**，然後選擇 `Packages/com.vrclearn.unitydecorator/package.json`。

<details>
<summary><strong>直接下載 UnityPackage</strong></summary>

從[最新發行版](https://github.com/VRCLearn/UnityDecorator/releases/latest)下載 `.unitypackage` 並匯入 Unity。檔案位於 `Assets/VRCLearn/UnityDecorator`。

</details>

<a id="usage" name="usage"></a>

## 使用指南

若找不到按鈕，請在場景檢視的 **Overlays** 選單中啟用 **UnityDecorator**。取樣數沿用專案設定，專案未啟用 MSAA 時會要求 4×，實際值取決於裝置支援。請勿同時啟用多個場景檢視 MSAA 工具。

### 還原預設設定

點選頁首的還原預設設定按鈕或選擇 **Tools → UnityDecorator → Restore Default Settings** 會關閉 MSAA，保留共用語言與各工具設定。MSAA 設定儲存在以下檔案中。

`UserSettings/UnityDecorator/UnityDecorator.Settings.asset`

## UnityDecorator 套件

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 授權條款

可選 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）。授權範圍見 [NOTICE.md](../NOTICE.md)。
