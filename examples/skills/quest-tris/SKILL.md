---
name: quest-tris
description: 사용자가 SurgicalRoom에서 삼각형 수를 줄이는 두 가지 실험을 요청할 때 쓴다. 카트 위 복사본을 끌 때와 세 모형의 detail을 낮출 때 각각 얼마나 줄어드는지 비교한다.
---

# 수술실 모형의 삼각형 수 비교

## 시작 전

이 프로젝트의 CLAUDE.md 또는 AGENTS.md에서 목표 기기를 읽는다. 모든 명령은 `demo-project`에서 실행한다.

1. `unity status --project-path .`로 프로젝트 경로와 ready 상태를 확인한다. 경로나 상태가 맞지 않거나 에디터가 Play 모드나 배치 모드이면 멈춘다.
2. `unity command --project-path . scene list_open`으로 열린 씬을 조회한다. 목록에 `Assets/Scenes/SurgicalRoom.unity` 한 건만 있고 isLoaded와 isActive가 모두 true일 때만 진행한다. 다른 씬이 열려 있으면 알리고 멈춘다.
3. isDirty가 true면 아직 저장하지 않은 변경이 있다고 알리고 계속할지 묻는다. 씬은 저장하지 않고 열린 상태로 둔다.

## 처음 상태

`unity command --project-path . gameobject find --type ScanModel`로 아래 경로를 찾는다.

- `/Cart/Skull_Scan_Raw (1)`
- `/Scan_Table/Skull_Scan_Raw`
- `/Side_Table/Spine_Scan_Raw`

`unity command --project-path . scene get_hierarchy`로 모형과 부모 물체의 활성 상태를 확인한다. 아래 명령의 "경로"에 각 물체의 실제 경로를 넣고 detail을 기록한다. 세 물체가 모두 켜져 있고 detail이 각각 7일 때만 진행한다.

```text
unity command --project-path . component get_properties --target "경로" --type ScanModel
```

`unity command --project-path . editor invoke_menu --path "Tools/물체 갤러리"`로 창을 연다. 목표 기기를 선택하고 검색어를 지운다. 갤러리를 캡처한 뒤 물체 수와 Tris 합계, 맨 앞 세 모형의 이름을 적는다.

```text
unity command --project-path . capture editor_window --window "물체 갤러리" --output-path Screenshots/now.png
```

## 두 가지 실험

실험마다 갤러리 숫자가 바뀌면 물체 수와 Tris 합계를 기록하고 위 캡처 명령에서 출력 경로만 바꿔 같은 창을 찍는다.

1. 카트 위 복사본만 끈다. `Screenshots/copy-off.png`를 찍고 같은 명령에 `--active true`를 넣어 다시 켠다. 물체 수와 합계가 처음과 같아야 다음 실험을 진행한다.

```text
unity command --project-path . gameobject set_active --target "/Cart/Skull_Scan_Raw (1)" --active false
```

2. 복사본을 포함해 위 세 경로의 detail만 각각 6으로 낮춘다. `Screenshots/detail-6.png`를 찍은 뒤 각 물체의 detail을 7로 되돌린다.

```text
unity command --project-path . component set_field --target "경로" --component ScanModel --field detail --value 6
```

## 숫자가 바뀌지 않거나 오류가 날 때

숫자가 그대로라면 갤러리 창만 닫았다가 다시 연다. 목표 기기와 검색어를 확인한 뒤에도 수치가 맞지 않으면 비교를 멈춘다. 캡처에 실패하면 원인을 알리고 멈춘다. 카메라 화면으로 갤러리 수치를 대신하지 않는다.

오류가 나거나 비교를 중단해도 이번에 바꾼 값만 되돌린다. 복구에 실패하면 해당 경로와 현재 값을 알리고 다음 실험은 시작하지 않는다.

## 결과

마지막으로 활성 상태와 detail, 물체 수와 합계가 처음과 같은지 확인한다. 두 실험을 마치면 조건별 물체 수와 Tris 합계, 처음보다 줄어든 수를 표에 적고 갤러리 화면 세 장을 첨부한다.
씬 합계에는 카메라 밖 물체도 들어간다. 이 수치로 기기의 프레임당 삼각형 수나 FPS를 추정하지 않는다.
