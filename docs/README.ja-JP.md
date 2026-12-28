<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="assets/icon.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<strong>日本語</strong>&nbsp;·&nbsp;<a href="README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<a href="README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/banners/ja-JP.svg" width="100%" alt="UnityDecorator · 4 つのツールの共通設定 シーンビューのアンチエイリアス"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/UnityDecorator/"><img src="assets/buttons/ja-JP/vpm.svg" alt="VPM でインストール"></a>
  <a href="https://github.com/VRCLearn/UnityDecorator/releases/latest"><img src="assets/buttons/ja-JP/download.svg" alt=".unitypackage をダウンロード"></a>
  <a href="#install-via-git"><img src="assets/buttons/ja-JP/upm.svg" alt="Git でインストール"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/UnityDecorator?label=version&amp;color=5b5e6c" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; エディター専用 &nbsp; · &nbsp; <a href="guide.ja-JP.md#installation">インストール</a> &nbsp; · &nbsp; <a href="guide.ja-JP.md">はじめに</a>
</p>

**VPM でインストール**すると、4 つのツール、EditorIcons、VRCIcons が一緒に入ります。Git と `.unitypackage` で追加されるのは共通設定とシーンビューの MSAA のみです。

## 主な機能

### ツール全体の言語を切り替える

**Tools → UnityDecorator → Settings** または **Preferences → UnityDecorator** を開きます。ページ上部で言語を選ぶと、インストール済みのすべての Decorator ツールに反映されます。

<p align="center"><img src="assets/demos/ja-JP/settings.svg" alt="ツール全体の言語を切り替える"></p>

### 各ツールの設定と更新

一覧でツールを選ぶと、その設定画面が開きます。名前の横に現在のバージョンが表示されます。同じ行の更新確認ボタンで、そのツールだけの更新を確認できます。

<p align="center"><img src="assets/demos/ja-JP/updates.svg" alt="ツールごとに更新を確認"></p>

### シーンビューのアンチエイリアス

ビルトインレンダーパイプラインでは、シーンビューの **MSAA** または言語欄の下の **Scene View MSAA** で切り替えます。初期値はオフで、すべてのシーンビューに反映されます。ゲームビュー、品質設定、シーンアセットには影響しません。

<p align="center"><img src="assets/demos/ja-JP/msaa.svg" alt="シーンビューのアンチエイリアス"></p>

<a id="install-via-git"></a>

## Git でインストール

Unity で **Window → Package Manager → + → Add package from git URL** を選び、次の URL を貼り付けて **Add** を押します。

```text
https://github.com/VRCLearn/UnityDecorator.git?path=/Packages/com.vrclearn.unitydecorator
```

## UnityDecorator ツールセット

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [EditorIcons](https://github.com/VRCLearn/EditorIcons) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## ライセンス

[MIT](../LICENSE-MIT.md) または [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）を選べます。許諾範囲は [NOTICE.md](../NOTICE.md) をご覧ください。
