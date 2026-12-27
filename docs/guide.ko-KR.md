# 시작하기

[UnityDecorator](README.ko-KR.md)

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
