# Unity에서 쓰는 스킬

## 가장 자주 쓴 스킬

Claude Code에서 제가 가장 많이 호출한 Unity 스킬은 [unity-headless](skills/unity-headless/SKILL.md)입니다. 에디터 창을 띄우지 않고 자동 플레이나 버튼 입력을 검증할 때 쓰는데, 공개본에는 기존 테스트를 실행하고 실패 원인을 찾는 절차를 담았습니다.

```text
$unity-headless 인벤토리에서 아이템을 두 번 눌렀을 때 수량을 검사하는
Play Mode 테스트가 있으면 실행하고 실패한 경우 기대값과 실제 값을 알려 줘.
```

수술실 예제에는 자동 테스트가 없으므로 Unity CLI와 해당 테스트가 있는 프로젝트에서 실행합니다.

## 내 프로젝트에 스킬 복사하기

`Assets`, `Packages`, `ProjectSettings`가 나란히 있는 프로젝트 루트에 도구별 스킬 폴더를 만들고 [examples/skills](skills)에서 필요한 스킬을 **폴더째** 복사합니다. 같은 이름의 폴더가 있으면 복사 전에 내용을 비교합니다.

[unity-headless](skills/unity-headless)를 복사했다면 프로젝트 루트에서 새 대화를 열어 아래와 같이 호출합니다.

| 도구 | 프로젝트 안의 파일 위치 | 직접 호출 |
|---|---|---|
| [Codex CLI](https://developers.openai.com/codex/skills/) | `.agents/skills/unity-headless/SKILL.md` | `$unity-headless` |
| [Claude Code](https://code.claude.com/docs/en/skills) | `.claude/skills/unity-headless/SKILL.md` | `/unity-headless` |

## Unity 공식 스킬 설치하기

에디터 버전을 찾거나 테스트를 돌릴 때는 `unity-cli`를 자주 씁니다. 수술실 실습에서 카트 위 두개골을 끄면 저장하기 전까지는 Scene 파일에 변화가 없어 `unity-pipeline`으로 에디터에서 직접 확인합니다.

| Unity 공식 스킬 | Codex에 보낼 요청 예시 |
|---|---|
| [unity-cli](https://docs.unity.com/en-us/unity-cli/use-unity-cli) | `$unity-cli 새로 설치하지 말고 이 프로젝트의 Unity 버전이 내 컴퓨터에 있는지만 확인해 줘.` |
| [unity-pipeline](https://docs.unity.com/en-us/unity-cli/unity-pipeline/unity-pipeline-package) | `$unity-pipeline 지금 열린 Scene에서 이름에 Skull이 들어간 물체의 경로와 활성 상태를 알려 줘.` |

[Unity CLI를 설치](../guide/00-준비.txt)한 뒤 프로젝트 루트에서 아래 명령 중 하나를 실행합니다. `--local`을 붙이면 두 스킬이 현재 프로젝트에만 설치됩니다.

**Codex CLI**

```sh
unity skill install codex --local --skill unity-cli --skill unity-pipeline
```

**Claude Code**

```sh
unity skill install claude-code --local --skill unity-cli --skill unity-pipeline
```

에디터에서 명령을 받는 `com.unity.pipeline` 패키지는 [수술실 프로젝트](../demo-project/Packages/manifest.json)에 이미 들어 있습니다.

**다른 Unity 6 프로젝트**에 이 패키지가 없다면 프로젝트 루트에서 아래 명령을 실행해 `Packages/manifest.json`에 추가합니다.

```sh
unity pipeline install --project-path .
```

프로젝트를 열고 컴파일이 끝나면 `unity status --project-path .`로 경로와 `ready` 상태를 확인합니다. 에디터 버전만 조회할 때는 이 패키지가 필요 없습니다.

## 응용 예제

두 예제도 `unity-headless`와 나란히 스킬 폴더에 복사합니다. 스킬 이름 앞에 Codex에서는 `$`를, Claude Code에서는 `/`를 붙입니다.

### [ui-check](skills/ui-check/SKILL.md)로 버튼 글자 확인하기

```text
$ui-check 설정 화면의 시작 버튼을 작은 화면과 큰 화면에서 각각 캡처하고
영어로 바꿨을 때도 글자와 테두리 사이에 여백이 남는지 확인해 줘.
```

강의 74~75쪽에서 다룬 예시입니다. 프로젝트에 맞게 버튼 이름과 언어를 바꿔 실행합니다.

### [unity-meta-check](skills/unity-meta-check/SKILL.md)로 에셋 이동 확인하기

```text
$unity-meta-check 파일을 수정하지 말고 Assets에서 빠진 .meta 파일과 중복 GUID를 찾아 줘.
```

파일 탐색기에서 에셋만 옮기고 `.meta`를 원래 위치에 남겨 두면 Unity가 새 GUID를 만들어 기존 참조가 끊길 수 있습니다.

`demo-project`가 보이는 폴더에서 아래 명령으로 [검사 스크립트](skills/unity-meta-check/scripts/check_meta.py)를 실행합니다. Python 3 실행 명령이 `python3`라면 첫 단어만 바꿉니다.

```sh
python examples/skills/unity-meta-check/scripts/check_meta.py demo-project/Assets
```

## SKILL.md 작성 예시

```markdown
---
name: ui-check
description: Unity에서 버튼 크기나 문구를 바꾼 뒤 두 화면 크기에서 글자 잘림을 확인한다.
---

같은 메뉴를 두 해상도에서 열어 버튼을 캡처하고 글자가 잘렸다면 해상도와 언어, 잘린 위치를 기록한다.
```

`name`에는 스킬 폴더와 같은 이름을, `description`에는 이 스킬을 쓸 상황을 적습니다. 스킬 안에는 필요한 폴더만 만들고 게임에 쓰는 파일은 Unity 프로젝트의 `Assets/`에 둡니다.

| 폴더 | 용도 |
|---|---|
| 스킬의 `scripts/` | [check_meta.py](skills/unity-meta-check/scripts/check_meta.py)처럼 스킬이 실행할 코드 |
| 스킬의 `references/` | 작업 중 참고할 문서 |
| 스킬의 `assets/` | 결과물을 만들 때 사용할 템플릿 |
| Unity 프로젝트의 `Assets/` | Scene, C# 스크립트, 텍스처, 머티리얼 등 게임에 쓰는 파일 |

[quest-tris](../demo-project/.agents/skills/quest-tris/SKILL.md)는 본문에 Scene 경로와 모형 이름을 지정해 둔 [수술실 실습](../demo-project) 전용 스킬입니다. 목표 기기처럼 매번 적용할 조건은 [AGENTS.md](../demo-project/AGENTS.md)에 따로 적었습니다. Claude Code에서 실습할 때는 [05 비교 절차](../guide/05-스킬-만들기.txt)에서 복사 경로를 확인합니다.

## 강의 77쪽 참고 자료

- 프로젝트 규칙 작성과 `/init` 사용법은 [Codex](https://developers.openai.com/codex/guides/agents-md/)와 [Claude Code](https://code.claude.com/docs/en/memory) 문서에서 확인할 수 있습니다.
- [skill-creator](https://github.com/anthropics/skills/tree/main/skills/skill-creator)는 스킬 작성과 평가, [brainstorming](https://github.com/obra/superpowers/tree/main/skills/brainstorming)은 개발 전 요구사항을 구체화할 때 쓰는 예시입니다.
- [Unity 공식 플러그인](https://github.com/Unity-Technologies/unity-agent-plugin)과 [Unity 스킬 목록](https://github.com/Unity-Technologies/skills)에서 다른 작업에 맞는 스킬을 찾을 수 있습니다.
