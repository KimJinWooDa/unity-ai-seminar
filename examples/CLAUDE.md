# 수술실 예제

Unity 6000.3.28f1과 Built-in 렌더 파이프라인을 사용한다. 시연에 쓰는 씬은 `Assets/Scenes/SurgicalRoom.unity`다.

## 목표 기기

목표 기기는 Meta Quest 2다. 모형을 비교할 때는 갤러리의 Tris 합계를 쓰고 프레임 시간과 FPS는 기기에서 측정한 값만 보고한다.

## 작업 규칙

- `demo-project`에서 `unity status --project-path .`로 경로와 ready 상태를 확인한 뒤 `unity command --project-path . scene list_open`으로 수술실 씬만 열려 있는지 확인한다.
- 씬과 에셋은 Unity CLI로 다룬다. .unity와 .asset 파일을 직접 편집하지 않는다.
- 에디터 코드는 Assets/Editor에, 실행 중에 쓸 코드는 Assets/Demo에 둔다. 요청한 파일만 수정한다.
- 어느 물체를 바꿀지 불분명하면 먼저 묻는다. 비교가 끝나면 바꾼 값을 원래대로 돌린다.
- 씬을 저장하기 전에는 어느 물체의 무슨 값을 바꿨는지 알리고 허락을 받는다.
- 컴파일 오류가 없는지 확인하고 화면을 바꿨다면 해당 창을 열어 캡처한다.
