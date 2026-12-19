<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.unitydecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <strong>日本語</strong> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ja-JP/overview.svg" width="100%" alt="UnityDecorator · 4 つのツールの共通設定 シーンビューのアンチエイリアス"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/UnityDecorator/"><img src="assets/buttons/ja-JP/vpm.svg" alt="VPM でインストール"></a>
  <a href="https://github.com/VRCLearn/UnityDecorator/releases/latest"><img src="assets/buttons/ja-JP/download.svg" alt=".unitypackage をダウンロード"></a>
  <a href="#install-via-git"><img src="assets/buttons/ja-JP/upm.svg" alt="Git でインストール"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; エディター専用 &nbsp; · &nbsp; <a href="#installation">インストール</a> &nbsp; · &nbsp; <a href="#usage">使い方</a></p>

**VPM でインストール**すると、4 つのツールと VRCIcons が一緒に入ります。Git と `.unitypackage` で追加されるのは共通設定とシーンビューの MSAA のみです。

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

<a id="installation" name="installation"></a>

## インストール

**Unity 2022.3 以降**が必要です。プロジェクトごとに 1 つだけインストールしてください。エディター内でのみ動作します。

### VPM

**VCC または ALCOMD3 をお使いの場合**は、[VPM リポジトリを追加](https://vrclearn.github.io/UnityDecorator/)し、プロジェクトに **UnityDecorator** をインストールします。

<details>
<summary><strong>VPM リポジトリを手動で追加する</strong></summary>

次の URL をパッケージマネージャーに貼り付けます。

```text
https://vrclearn.github.io/UnityDecorator/index.json
```

</details>

同じリポジトリから各ツールを個別にインストールして単独で使えます。VPM の最小バージョン指定は [package.json](../Packages/com.vrclearn.unitydecorator/package.json) を参照してください。

<a id="install-via-git" name="install-via-git"></a>

### Git でインストール

Package Manager で **Add package from git URL** を選び、次の URL を入力します。バージョンを固定するには末尾に `#` と[リリースタグ](https://github.com/VRCLearn/UnityDecorator/releases)を付けます。

```text
https://github.com/VRCLearn/UnityDecorator.git?path=/Packages/com.vrclearn.unitydecorator
```

ローカルに取得済みの場合は **Add package from disk** を選び、`Packages/com.vrclearn.unitydecorator/package.json` を指定します。

<details>
<summary><strong>UnityPackage を直接ダウンロードする</strong></summary>

[最新リリース](https://github.com/VRCLearn/UnityDecorator/releases/latest)から `.unitypackage` をダウンロードし、Unity にインポートします。ファイルは `Assets/VRCLearn/UnityDecorator` に配置されます。

</details>

<a id="usage" name="usage"></a>

## 使い方

ボタンが見えない場合はシーンビューの **Overlays** で **UnityDecorator** を有効にします。プロジェクトのサンプル数を使用し、無効なら 4× を要求します。実際の値はデバイスによって異なります。シーンビューの MSAA ツールは 1 つだけ有効にしてください。

### 設定をリセット

ページ上部のリセットボタンまたは **Tools → UnityDecorator → Restore Default Settings** で MSAA をオフにできます。共通言語と各ツールの設定は維持されます。MSAA 設定の保存先は次のとおりです。

`UserSettings/UnityDecorator/UnityDecorator.Settings.asset`

## UnityDecorator ツールセット

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## ライセンス

[MIT](../LICENSE-MIT.md) または [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）を選べます。許諾範囲は [NOTICE.md](../NOTICE.md) をご覧ください。
