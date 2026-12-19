<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.unitydecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <strong>한국어</strong> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ko-KR/overview.svg" width="100%" alt="UnityDecorator · 네 가지 도구의 공통 설정 씬 뷰 안티앨리어싱"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/UnityDecorator/"><img src="assets/buttons/ko-KR/vpm.svg" alt="VPM으로 설치"></a>
  <a href="https://github.com/VRCLearn/UnityDecorator/releases/latest"><img src="assets/buttons/ko-KR/download.svg" alt=".unitypackage 다운로드"></a>
  <a href="#install-via-git"><img src="assets/buttons/ko-KR/upm.svg" alt="Git으로 설치"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 에디터 전용 &nbsp; · &nbsp; <a href="#installation">설치</a> &nbsp; · &nbsp; <a href="#usage">사용 안내</a></p>

**VPM으로 설치**하면 도구 4개와 VRCIcons가 함께 설치됩니다. Git과 `.unitypackage`는 공통 설정과 씬 뷰 MSAA만 설치합니다.

## 주요 기능

### 모든 도구의 언어 변경

**Tools → UnityDecorator → Settings** 또는 **Preferences → UnityDecorator**를 엽니다. 페이지 상단에서 언어를 선택하면 설치된 모든 Decorator 도구에 적용됩니다.

<p align="center"><img src="assets/demos/ko-KR/settings.svg" alt="모든 도구의 언어 변경"></p>

### 도구 설정 및 업데이트

목록에서 도구를 선택하면 해당 설정이 열립니다. 이름 옆에 현재 버전이 표시됩니다. 같은 행의 업데이트 확인 버튼으로 해당 도구의 새 버전을 확인하세요.

<p align="center"><img src="assets/demos/ko-KR/updates.svg" alt="도구별 업데이트 확인"></p>

### 씬 뷰 안티앨리어싱

빌트인 렌더 파이프라인에서 씬 뷰의 **MSAA** 또는 언어 아래 **Scene View MSAA**를 켭니다. 기본값은 꺼짐이며 모든 씬 뷰에 적용됩니다. 게임 뷰, 프로젝트 품질 설정, 씬 에셋에는 영향을 주지 않습니다.

<p align="center"><img src="assets/demos/ko-KR/msaa.svg" alt="씬 뷰 안티앨리어싱"></p>

<a id="installation" name="installation"></a>

## 설치

**Unity 2022.3 이상**이 필요합니다. 프로젝트마다 한 번만 설치하세요. 에디터에서만 실행됩니다.

### VPM

**VCC 또는 ALCOMD3를 사용하시나요?** [VPM 저장소를 추가](https://vrclearn.github.io/UnityDecorator/)한 다음 프로젝트에 **UnityDecorator**를 설치하세요.

<details>
<summary><strong>VPM 저장소 직접 추가</strong></summary>

다음 URL을 패키지 관리자에 붙여 넣으세요.

```text
https://vrclearn.github.io/UnityDecorator/index.json
```

</details>

같은 저장소에서 각 도구를 따로 설치해 독립적으로 쓸 수 있습니다. VPM이 설치하는 패키지별 최소 버전은 [package.json](../Packages/com.vrclearn.unitydecorator/package.json)에서 확인하세요.

<a id="install-via-git" name="install-via-git"></a>

### Git으로 설치

Package Manager에서 **Add package from git URL**을 선택하고 아래 URL을 입력하세요. 특정 버전을 고정하려면 끝에 `#`과 [릴리스 태그](https://github.com/VRCLearn/UnityDecorator/releases)를 붙이세요.

```text
https://github.com/VRCLearn/UnityDecorator.git?path=/Packages/com.vrclearn.unitydecorator
```

로컬에 소스가 있다면 **Add package from disk**를 선택한 다음 `Packages/com.vrclearn.unitydecorator/package.json`을 지정하세요.

<details>
<summary><strong>UnityPackage 직접 다운로드</strong></summary>

[최신 릴리스](https://github.com/VRCLearn/UnityDecorator/releases/latest)에서 `.unitypackage`를 내려받아 Unity로 임포트하세요. 파일은 `Assets/VRCLearn/UnityDecorator`에 설치됩니다.

</details>

<a id="usage" name="usage"></a>

## 사용 안내

버튼이 숨겨져 있으면 씬 뷰의 **Overlays** 메뉴에서 **UnityDecorator**를 켜세요. 프로젝트의 샘플 수를 사용하며 MSAA가 꺼져 있으면 4배를 요청합니다. 실제 값은 기기에 따라 다릅니다. 씬 뷰 MSAA 도구는 하나만 사용하세요.

### 설정 초기화

페이지 상단의 초기화 버튼 또는 **Tools → UnityDecorator → Restore Default Settings**를 사용하면 MSAA만 꺼집니다. 공통 언어와 개별 설정은 유지됩니다. MSAA 설정 파일은 다음과 같습니다.

`UserSettings/UnityDecorator/UnityDecorator.Settings.asset`

## UnityDecorator 도구 모음

[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 라이선스

[MIT](../LICENSE-MIT.md) 또는 [Apache-2.0](../LICENSE-APACHE.md) 중 선택하세요(`MIT OR Apache-2.0`). 허용 범위는 [NOTICE.md](../NOTICE.md)를 참조하세요.
