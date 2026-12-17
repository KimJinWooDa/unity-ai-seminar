---
name: scene-budget
description: 유니티 Scene의 Tris가 Quest 권장 범위 안인지 확인할 때 쓴다. Scene 성능 지도 창을 Quest 2와 Quest 3로 캡처하고, 같은 모델이 두 번 들어간 곳이 있으면 복사본을 끈 상태도 캡처해서 표로 보고한다.
---

# Scene Tris 확인

## 언제 쓰나
- Scene에 모델을 넣거나 바꾼 뒤
- "Quest에서 돌아갈까?", "Tris 확인해 줘" 같은 요청을 받았을 때

## 절차
1. `unity status`로 에디터가 ready인지 확인한다. ready가 아니면 멈추고 알린다.
2. Tools > Scene 성능 지도 창을 연다. 메뉴는 `unity command editor invoke_menu`로 실행한다.
3. 창의 기기 선택을 Quest 2로 두고 창을 캡처한다.
   unity command capture editor_window --window "Scene 성능 지도" --output-path Screenshots/quest2.png
4. Quest 3로 바꿔 Screenshots/quest3.png로 캡처한다.
5. Tris 목록에서 이름과 Tris 수가 같은 물체를 찾는다. 있으면 복사본을 `unity command gameobject set_active`로 끄고, Quest 2로 Screenshots/without-copy.png를 캡처한 뒤 바로 다시 켠다.
6. Scene은 저장하지 않는다.

## 보고
- 아래 표와 캡처 세 장을 보여 준다.

| 상태 | Tris 합계 | Quest 2 | Quest 3 |
|---|---|---|---|
| 지금 | | 범위 안, 넘음 | 범위 안, 넘음 |
| 복사본을 끈 상태 | | | |

- Tris가 많은 물체 3개의 이름과 Tris 수를 적는다.

## 참고
- 명령의 매개변수는 `unity command <이름> --help`로 확인한다.
- 권장 범위는 Meta 안내를 따른다. Quest 2는 75만에서 100만, Quest 3는 130만에서 180만이다.
