# 수술실 실습

- Unity 6000.3.28f1, Built-in Render Pipeline
- 실습 Scene은 `Assets/Scenes/SurgicalRoom.unity`, 목표 기기는 Meta Quest 2다.
- 갤러리의 Tris 합계는 모형을 비교할 때만 쓴다. FPS와 프레임 시간은 기기에서 측정한 값만 보고한다.

## 작업 규칙

- Unity를 조작하기 전에 `demo-project`에서 `unity status --project-path .`를 실행한다. 대상 프로젝트가 맞고 상태가 `ready`이면 `unity command --project-path . scene list_open`으로 수술실만 열려 있는지 확인한다.
- Scene과 에셋은 Unity CLI로 수정한다. `.unity`와 `.asset` 파일을 직접 편집하지 않는다.
- 에디터 도구는 `Assets/Editor`, 모형을 만드는 코드는 `Assets/Demo`에 둔다. 요청받은 파일만 수정한다.
- 이름이 비슷한 물체는 Hierarchy 경로로 구분한다. 어느 쪽을 바꿀지 불분명하면 먼저 묻는다.
- 비교가 끝나거나 중단되면 이번에 변경한 값만 복원한다. Scene을 저장하려면 변경한 물체와 값을 설명하고 먼저 허락을 받는다.
- 코드를 수정한 뒤 컴파일 오류를 확인한다. 창의 표시나 동작을 바꿨다면 해당 Editor Window를 열고 결과를 캡처한다.
