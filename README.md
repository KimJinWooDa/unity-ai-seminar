# Unity와 AI 세미나

Claude Code에서 제가 가장 자주 쓴 Unity 스킬은 [unity-headless](examples/skills/unity-headless/SKILL.md)로, 에디터 창을 띄우지 않고 기존 테스트를 실행해 실패 원인을 찾는 부분을 추려 공개했습니다.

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
    <tr>
      <td height="44"><a href="https://github.com/epoko77-ai/im-not-ai">humanize-korean</a></td>
      <td align="center">외부 공개 스킬</td>
      <td>사실과 수치는 그대로 두고 AI가 쓴 한글 문장 다듬기</td>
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

Unity Hub의 **Projects > Add > Add project from disk**에서 다운로드 방식에 맞는 폴더를 선택해 Unity `6000.3.28f1`로 엽니다.

- 세미나 ZIP 또는 `git clone` → `unity-ai-seminar/`
- [GitHub ZIP](https://github.com/KimJinWooDa/unity-ai-seminar/archive/refs/heads/main.zip) → `unity-ai-seminar-main/`

**Codex로 갤러리를 직접 만들려면** [00 준비](guide/00-준비.txt)부터 시작하고, 위 폴더에서 터미널 명령을 실행 후 `[요청]` 아래 문장은 Codex 대화창에 입력합니다.

### 완성 코드로 물체 갤러리 열기

Unity에서 `Assets/Scenes/SurgicalRoom.unity`를 열고 `Assets` 아래에 `Editor` 폴더를 만듭니다.<br>
아래 파일 하나만 `Editor` 폴더에 복사한 뒤 파일 이름 앞의 `03-`을 지웁니다.

<table>
  <thead>
    <tr>
      <th align="left" height="42" width="390">복사할 파일</th>
      <th align="left" height="42" width="439">복사 후 경로</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td height="48"><a href="answer/03-ObjectGallery.cs"><code>answer/<wbr>03-ObjectGallery.cs</code></a></td>
      <td height="48"><code>Assets/Editor/<wbr>ObjectGallery.cs</code></td>
    </tr>
  </tbody>
</table>

<details>
<summary>ObjectGallery.cs 파일이 이미 있다면</summary>

[02 실습](guide/02-창-만들기.txt)의 코드와 [03 완성 코드](answer/03-ObjectGallery.cs)는 클래스 이름이 같아 두 파일을 함께 넣으면 컴파일 오류가 납니다.

두 코드를 먼저 비교하고 `Assets/Editor/ObjectGallery.cs`의 내용만 완성 코드로 교체합니다.

</details>

컴파일이 끝나면 **Tools > 물체 갤러리**에서 `Skull`을 검색해 **복사본**을 선택합니다.

<details>
<summary>카트 위 두개골 찾기 (시연)</summary>

두개골 카드 두 장 중 **복사본**을 누르면 상단에 `/Cart/Skull_Scan_Raw (1)`이 표시됩니다.

![두개골 복사본을 선택한 뒤 Skull을 검색하는 시연](docs/gif/selection.gif)

</details>

## 프로젝트 구조

<table>
  <thead>
    <tr>
      <th align="left" height="42" width="331">찾는 내용</th>
      <th align="left" height="42" width="498">프로젝트 내 위치</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td height="44">00~06 실습 안내</td>
      <td height="44"><a href="guide/"><code>guide/</code></a></td>
    </tr>
    <tr>
      <td height="44">목표 기기와 씬&nbsp;저장&nbsp;규칙</td>
      <td height="44"><a href="AGENTS.md"><code>AGENTS.md</code></a></td>
    </tr>
    <tr>
      <td height="44">삼각형 수 비교와 복원 순서</td>
      <td height="44"><a href=".agents/skills/quest-tris/SKILL.md"><code>.agents/skills/<wbr>quest-tris/<wbr>SKILL.md</code></a></td>
    </tr>
    <tr>
      <td height="44">다른 프로젝트에 복사할 스킬</td>
      <td height="44"><a href="examples/skills/"><code>examples/<wbr>skills/</code></a></td>
    </tr>
  </tbody>
</table>

<details>
<summary>전체 폴더 구조 보기</summary>

```text
프로젝트 폴더
├─ Assets/
│  ├─ Scenes/SurgicalRoom.unity          수술실 씬
│  ├─ Editor/ObjectGallery.cs            실습 중 만들거나 복사하는 파일
│  └─ Demo/
│     ├─ Materials/                      모형에 쓰는 머티리얼
│     └─ ScanModel.cs                    모형의 메시 생성
├─ Packages/                             패키지 목록과 버전
├─ ProjectSettings/                      Unity 버전과 프로젝트 설정
├─ .agents/skills/quest-tris/SKILL.md    삼각형 수 비교와 원래 값 복원
├─ AGENTS.md                             목표 기기와 씬 저장 규칙
├─ CLAUDE.md                             Claude Code에서 AGENTS.md 불러오기
├─ answer/                               단계별 갤러리 예제 코드
├─ examples/skills/                      다른 프로젝트에 복사할 스킬
├─ guide/                                00~06 실습 안내
└─ docs/                                 갤러리 화면과 시연 GIF
```

</details>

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
