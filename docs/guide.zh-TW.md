# 使用指南

[UnityDecorator](README.zh-TW.md)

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
