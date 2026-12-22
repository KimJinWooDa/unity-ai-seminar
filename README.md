# Unity와 AI 세미나

Claude Code에서 제가 가장 자주 쓴 Unity 스킬은 [unity-headless](examples/skills/unity-headless/SKILL.md)입니다. 에디터 창을 띄우지 않고 게임을 검증하는 과정에서 기존 테스트를 실행하고 실패 원인을 찾는 부분을 추려 공개했습니다.

[Unity 스킬 설치 방법과 사용 예시](examples/README.md)

<table>
  <thead>
    <tr>
      <th width="196" height="44">스킬</th>
      <th width="174">출처</th>
      <th width="456">용도</th>
    </tr>
  </thead>
  <tbody>
    <tr><th colspan="3" align="left" height="50">자주 쓰는 스킬</th></tr>
    <tr>
      <td height="44"><a href="examples/skills/unity-headless/SKILL.md">unity-headless</a></td>
      <td align="center">저장소 내 스킬</td>
      <td>Edit Mode와 Play Mode 테스트 실행</td>
    </tr>
    <tr>
      <td height="44"><a href="https://docs.unity.com/en-us/unity-cli/use-unity-cli">unity-cli</a></td>
      <td align="center">Unity 공식 스킬</td>
      <td>프로젝트에 맞는 에디터 버전 찾기</td>
    </tr>
  </tbody>
  <tbody>
    <tr><th colspan="3" align="left" height="50">수술실 실습</th></tr>
    <tr>
      <td height="44"><a href="https://docs.unity.com/en-us/unity-cli/unity-pipeline/unity-pipeline-package">unity-pipeline</a></td>
      <td align="center">Unity 공식 스킬</td>
      <td>열린 Scene에서 카트 위 두개골 찾기</td>
    </tr>
    <tr>
      <td height="44"><a href=".agents/skills/quest-tris/SKILL.md">quest-tris</a></td>
      <td align="center">저장소 내 스킬</td>
      <td>복사본을 끄거나 모형의 정밀도를 낮췄을 때 삼각형 수 비교</td>
    </tr>
  </tbody>
  <tbody>
    <tr><th colspan="3" align="left" height="50">응용 예제</th></tr>
    <tr>
      <td height="44"><a href="examples/skills/ui-check/SKILL.md">ui-check</a></td>
      <td align="center">저장소 내 스킬</td>
      <td>두 해상도에서 버튼 글자가 잘리는지 확인</td>
    </tr>
    <tr>
      <td height="44"><a href="examples/skills/unity-meta-check/SKILL.md">unity-meta-check</a></td>
      <td align="center">저장소 내 스킬</td>
      <td>에셋을 옮긴 뒤 빠진 <code>.meta</code> 파일과 중복 GUID 찾기</td>
    </tr>
  </tbody>
</table>

## 수술실 실습 시작하기

Unity Hub에서 **`Assets`, `Packages`, `ProjectSettings`가 나란히 있는 폴더**를 선택해 Unity `6000.3.28f1`로 엽니다.

- 세미나 ZIP 또는 Git으로 받은 경우 → `unity-ai-seminar/`
- [GitHub ZIP](https://github.com/KimJinWooDa/unity-ai-seminar/archive/refs/heads/main.zip)을 풀었을 때 → `unity-ai-seminar-main/`

**Codex로 갤러리를 직접 만들려면** [00 준비](guide/00-준비.txt)부터 시작합니다. 위 폴더에서 터미널 명령을 실행하고 `[요청]` 아래 문장은 Codex 대화창에 입력합니다.

**완성된 예제 코드로 갤러리 열기**

1. Unity에서 `Assets/Scenes/SurgicalRoom.unity`를 엽니다.
2. `Assets/Editor` 폴더를 만들고 [03-ObjectGallery.cs](answer/03-ObjectGallery.cs)를 `ObjectGallery.cs`라는 이름으로 복사합니다. 02와 03은 클래스 이름이 같아 둘 중 하나만 넣습니다.
3. 컴파일이 끝난 뒤 **Tools > 물체 갤러리**에서 `Skull`을 검색하고 복사본을 선택하면 오른쪽 위에 `/Cart/Skull_Scan_Raw (1)`이 표시됩니다. 검색어를 지우면 아래 화면처럼 전체 목록이 보입니다.

![물체 갤러리에서 카트 위 두개골 복사본을 선택한 화면](docs/object-gallery.png)

## 프로젝트 구조

```text
unity-ai-seminar/                        Unity Hub에서 열 폴더
├─ Assets/
│  ├─ Scenes/SurgicalRoom.unity          수술실 실습 Scene
│  └─ Demo/
│     ├─ Materials/                      수술실 물체에 쓰는 머티리얼
│     └─ ScanModel.cs                    모형의 메시 생성
├─ Packages/                             패키지 목록과 버전
├─ ProjectSettings/                      Unity 버전과 프로젝트 설정
├─ .agents/skills/quest-tris/SKILL.md    삼각형 수 비교 절차
├─ AGENTS.md                             목표 기기와 Scene 저장 규칙
├─ CLAUDE.md                             Claude Code에서 AGENTS.md 불러오기
├─ answer/                               단계별 갤러리 예제 코드
├─ examples/skills/                      다른 프로젝트에 복사할 스킬
├─ guide/                                00~06 실습 순서
└─ docs/                                 갤러리 화면과 시연 GIF
```

`Assets/Editor/ObjectGallery.cs`는 [02 실습](guide/02-창-만들기.txt)에서 만듭니다. 숨김 폴더 `.agents` 안의 [SKILL.md](.agents/skills/quest-tris/SKILL.md)에는 두 실험의 순서와 복원 조건이 적혀 있습니다.

## 강의자료에서 이어 보기

| 쪽 | 실습 | 코드와 시연 |
|---|---|---|
| 74~77 | [스킬 구조와 설치](examples/README.md) | [버튼 글자 확인](examples/skills/ui-check/SKILL.md) |
| 85 | [00 준비](guide/00-준비.txt) | [Unity 버전](ProjectSettings/ProjectVersion.txt) |
| 86~89 | [01 에디터 연결과 모형 찾기](guide/01-연결.txt) | [수술실 Scene](Assets/Scenes/SurgicalRoom.unity) |
| 90 | [02 물체 갤러리 만들기](guide/02-창-만들기.txt) | [기본 코드](answer/02-ObjectGallery.cs) |
| 91~92 | [03 검색과 복사본 표시](guide/03-창-다듬기.txt) | [완성 코드](answer/03-ObjectGallery.cs), [카트 찾기](docs/gif/selection.gif) |
| 93 | [04 프로젝트 규칙](guide/04-지시-파일.txt) | [Quest 2와 3 비교](docs/gif/quest.gif) |
| 94 | [05 스킬의 비교 절차](guide/05-스킬-만들기.txt) | [복사본 끄기](docs/gif/copy.gif) |
| 95~97 | [06 삼각형 수 비교](guide/06-스킬로-확인.txt) | [두 실험과 복원](docs/gif/tris.gif) |
