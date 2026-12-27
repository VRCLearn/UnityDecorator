# はじめに

[UnityDecorator](README.ja-JP.md)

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
