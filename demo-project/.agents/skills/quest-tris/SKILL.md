---
name: quest-tris
description: SurgicalRoom에서 카트 위 복사본을 끌 때와 세 모형의 detail을 낮출 때 삼각형 수가 얼마나 줄어드는지 비교해 달라는 요청에 사용
---

# 수술실 모형의 삼각형 수 비교

## 시작 전

목표 기기는 이 프로젝트의 CLAUDE.md 또는 AGENTS.md에서 확인하세요. 모든 명령은 `demo-project`에서 실행하세요.

1. `unity status --project-path .`로 프로젝트 경로와 ready 상태를 확인하세요. 경로나 상태가 맞지 않거나 Unity Editor가 Play Mode 또는 Batch Mode라면 여기서 멈추세요.
2. `unity command --project-path . scene list_open`으로 열린 Scene을 조회하세요. 목록에 `Assets/Scenes/SurgicalRoom.unity` 하나만 있고 isLoaded와 isActive가 모두 true일 때만 진행하세요. 다른 Scene이 열려 있으면 알리고 멈추세요.
3. isDirty가 true라면 저장하지 않은 변경이 있다고 알리고 계속할지 물어보세요. Scene은 저장하지 말고 열어 두세요.

## 처음 상태

`unity command --project-path . gameobject find --type ScanModel`로 다음 세 경로를 찾으세요.

- `/Cart/Skull_Scan_Raw (1)`
- `/Scan_Table/Skull_Scan_Raw`
- `/Side_Table/Spine_Scan_Raw`

`unity command --project-path . scene get_hierarchy`로 모형과 부모 물체가 켜져 있는지 확인하세요. 아래 명령의 "경로" 자리에 각 물체의 실제 경로를 넣고 detail을 기록해 주세요. 세 물체가 모두 켜져 있고 detail이 각각 7일 때만 진행하세요.

```text
unity command --project-path . component get_properties --target "경로" --type ScanModel
```

`unity command --project-path . editor invoke_menu --path "Tools/물체 갤러리"`로 Editor Window를 열고 목표 기기를 선택한 뒤 검색어를 지우세요. 갤러리를 캡처한 뒤 물체 수와 Tris 합계, 맨 앞 세 모형의 이름을 적어 두세요.

```text
unity command --project-path . capture editor_window --window "물체 갤러리" --output-path Screenshots/now.png
```

## 두 가지 실험

실험마다 갤러리 숫자가 바뀌면 물체 수와 Tris 합계를 적어 두세요. 같은 Editor Window를 찍되 위 캡처 명령에서 출력 경로만 바꾸세요.

1. 카트 위 복사본만 끄고 `Screenshots/copy-off.png`를 찍으세요. 같은 명령에 `--active true`를 넣어 복사본을 다시 켜세요. 물체 수와 합계가 처음과 같을 때만 두 번째 실험으로 넘어가세요.

```text
unity command --project-path . gameobject set_active --target "/Cart/Skull_Scan_Raw (1)" --active false
```

2. 복사본을 포함한 세 모형의 detail만 각각 6으로 낮추세요. `Screenshots/detail-6.png`를 찍은 뒤 세 값 모두 7로 되돌리세요.

```text
unity command --project-path . component set_field --target "경로" --component ScanModel --field detail --value 6
```

## 숫자가 바뀌지 않거나 오류가 날 때

숫자가 그대로라면 물체 갤러리 Editor Window만 닫았다가 다시 여세요. 목표 기기와 검색어를 확인한 뒤에도 수치가 맞지 않으면 비교를 멈추세요. 캡처에 실패하면 원인을 알리고 멈추세요. Camera 화면으로 갤러리 수치를 대신하지 마세요.

오류가 나거나 비교를 중단해도 이번에 바꾼 값만 되돌리세요. 복구에 실패하면 해당 경로와 현재 값을 알리고 다음 실험을 시작하지 마세요.

## 결과

활성 상태와 detail, 물체 수와 합계가 처음과 같은지 확인하세요. 두 실험을 마치면 조건별 물체 수와 Tris 합계, 처음보다 줄어든 수를 표에 적고 갤러리 화면 세 장을 첨부해 주세요.
Scene 합계에는 Camera 밖의 물체도 포함돼요. 이 수치로 기기의 프레임당 삼각형 수나 FPS를 추정하지 마세요.
