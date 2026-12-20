# 수술실 예제

- Unity 6000.3.28f1, Built-in Render Pipeline
- 시연 Scene은 `Assets/Scenes/SurgicalRoom.unity`

## 목표 기기

Meta Quest 2

모형끼리 비교할 때는 갤러리의 Tris 합계를 써 주세요. 프레임 시간과 FPS는 기기에서 직접 측정한 값만 알려 주세요.

## 작업 규칙

- `demo-project`에서 `unity status --project-path .`로 프로젝트 경로와 ready 상태를 확인한 뒤 `unity command --project-path . scene list_open`으로 수술실 Scene만 열려 있는지 확인하세요.
- Scene과 Asset을 바꿀 때는 Unity CLI를 쓰세요. .unity와 .asset 파일은 직접 편집하지 마세요.
- Unity Editor용 코드는 Assets/Editor에, 실행 중에 쓸 코드는 Assets/Demo에 두고 요청한 파일만 수정하세요.
- 어느 물체를 바꿀지 모호하면 먼저 물어보세요. 비교가 끝나면 바꾼 값은 원래대로 돌려 주세요.
- Scene을 저장하기 전에는 어느 물체의 무슨 값을 바꿨는지 알리고 허락을 받으세요.
- 컴파일 오류가 없는지 확인하고 화면을 바꿨다면 해당 Editor Window를 열어 캡처해 주세요.
