---
name: unity-headless
description: Unity Editor 창을 띄우지 않고 기존 Edit Mode 또는 Play Mode 테스트를 실행하고, 결과 XML에서 실제로 실행한 테스트와 실패 원인을 확인할 때 사용한다.
---

# Unity 테스트를 백그라운드에서 실행하기

## 실행할 테스트 고르기

- 프로젝트 루트에서 `ProjectSettings/ProjectVersion.txt`, 설치된 에디터, Unity Test Framework와 테스트 코드를 확인한다. 프로젝트에 전용 실행 스크립트가 있으면 그 방법을 먼저 검토한다.
- 데이터나 에셋 참조는 Edit Mode, 입력 후 다음 프레임에서 바뀌는 상태는 Play Mode 테스트부터 찾는다. 요청한 동작을 검사하는 단언문이 있는지 읽는다.
- 같은 프로젝트가 이미 열려 있으면 해당 에디터의 Test Runner를 사용하거나 실행을 보류한다. 열려 있는 작업을 닫거나 잠금 파일을 지우지 않는다.
- 해당 테스트가 없으면 검사할 수 없는 동작을 밝힌다. 테스트 작성까지 요청받았다면 시작 조건, 입력, 기대 결과를 재현하는 최소 사례부터 만든다.

## Unity CLI로 실행하기

`unity test --help`에서 지원 옵션을 확인한다. 아래는 프로젝트 루트에서 실행하는 예다. 필요한 모드만 선택하고 기존 결과를 덮어쓰지 않도록 출력 파일명을 정한다.

```sh
unity test . --mode EditMode --output edit.xml --timeout 300 -- -disable-audio
unity test . --mode PlayMode --output play.xml --timeout 300 -- -disable-audio
```

특정 테스트만 실행할 때는 `--` 앞에 `--filter`와 실제 테스트 이름을 넣는다. 오디오를 끈 실행에서는 소리를 검증할 수 없다. 화면을 캡처할 때는 그래픽 장치가 필요하므로 `-nographics`를 추가하지 않는다.

## 결과 판정

종료 코드와 이번에 생성한 XML을 함께 확인한다. `test-case`에 원하는 테스트가 있는지, 실제로 실행됐는지, 결과가 `Passed`인지 확인한다. 0건, 건너뜀, 시간 초과, 이전 실행의 XML은 성공으로 세지 않는다.

실행한 모드, 테스트별 결과와 XML 경로를 남긴다. 실패 시 첫 오류와 기대값, 실제 값을 함께 적는다. 컴파일 단계에서 멈췄다면 테스트가 시작되지 않았다고 밝힌다. 에디터에서 확인한 결과로 기기의 입력이나 성능을 판정하지 않는다.
