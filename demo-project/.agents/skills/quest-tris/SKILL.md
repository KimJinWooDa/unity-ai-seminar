---
name: quest-tris
description: SurgicalRoom에서 카트 위 두개골 복사본만 끈 경우와 두개골 두 개 및 척추 한 개의 detail을 낮춘 경우의 삼각형 수를 비교한다.
---

# 수술실 모형의 삼각형 수 비교

## 시작 조건

`demo-project`에서 실행한다. [프로젝트 규칙](../../../AGENTS.md)의 연결 확인 절차에 따라 경로와 `ready` 상태를 확인한다.

```sh
unity command --project-path . editor status --format json
unity command --project-path . scene list_open
```

- `playMode`가 `stopped`이고 `Assets/Scenes/SurgicalRoom.unity` 하나만 열려 있어야 한다. `isLoaded`와 `isActive`는 모두 `true`여야 한다.
- 시작 전 `isDirty`가 `true`면 저장하지 않은 변경이 있다고 알리고 계속할지 묻는다. Scene을 저장하거나 다시 열지 않는다.

## 대상과 기준값

```sh
unity command --project-path . gameobject find --type ScanModel
unity command --project-path . scene get_hierarchy
unity command --project-path . component get_properties --target "/Cart/Skull_Scan_Raw (1)" --type ScanModel
```

`ScanModel` 검색 결과 중 아래 세 경로만 사용한다. 마지막 명령의 `--target`을 바꿔 각각 조회한다. 세 경로가 한 번씩만 나오고 부모와 모형이 모두 켜져 있으며 `detail`이 각각 7일 때만 진행한다.

- `/Cart/Skull_Scan_Raw (1)`
- `/Scan_Table/Skull_Scan_Raw`
- `/Side_Table/Spine_Scan_Raw`

```sh
unity command --project-path . editor invoke_menu --path "Tools/물체 갤러리"
unity command --project-path . capture editor_window --window "물체 갤러리" --output-path Screenshots/initial.png
```

갤러리가 열리지 않으면 03의 `Assets/Editor/ObjectGallery.cs`와 컴파일 상태를 확인하고 중단한다. 이전 캡처가 있다면 새 파일명을 쓴다. 목표 기기, 빈 검색란, 전체 물체 68개, 합계 1,129,104 Tris를 캡처에서 확인한다. 조건이 다르면 물체를 변경하지 않는다.

각 단계에서 갤러리가 갱신될 때까지 기다린다. 10초가 지나도 수치가 맞지 않거나 명령 또는 캡처가 실패하면 실험을 중단하고 마지막 절의 복원 절차를 따른다.

## 실험 1. 카트 위 복사본만 끄기

```sh
unity command --project-path . gameobject set_active --target "/Cart/Skull_Scan_Raw (1)" --active false
```

물체가 67개로 바뀌면 위 캡처 명령의 출력 파일명을 `copy-off.png`로 바꿔 기록한다. 같은 물체를 `--active true`로 복원한다. Hierarchy와 갤러리를 다시 확인해 세 모형이 모두 켜지고 물체 수와 Tris 합계가 처음과 같을 때만 다음 실험을 시작한다.

## 실험 2. 세 모형의 detail 낮추기

```sh
unity command --project-path . component set_field --target "/Cart/Skull_Scan_Raw (1)" --component ScanModel --field detail --value 6
```

위 명령의 `--target`을 바꿔 세 경로에 한 번씩 실행하고 변경에 성공한 경로를 기록한다. 세 값이 모두 6이고 각 모형이 81,920 Tris로 갱신되면 `detail-6.png`를 찍는다. 변경한 각 경로에 `--value 7`을 적용한다.

## 복원과 보고

- 이번에 바꾼 값만 되돌린다. 응답이 끊겼다면 같은 프로젝트에 다시 연결한 뒤 실제 값을 먼저 조회한다. 복원이 안 되면 해당 경로와 현재 값을 알리고 추가 실험을 중단한다.
- 세 모형의 활성 상태와 `detail`을 다시 조회하고 갤러리를 캡처해 물체 수와 합계를 비교한다. 복원 후에도 `isDirty`가 남을 수 있다. Scene은 저장하지 않는다.
- 처음, 복사본을 끈 상태, 세 값을 낮춘 상태의 갤러리 캡처와 실제 물체 수, Tris 합계, 감소량을 보고한다. 캡처하지 못한 값은 추정하지 않는다. 갤러리는 카메라 밖의 모형까지 합산하므로 FPS나 실제 프레임당 삼각형 수로 해석하지 않는다.
