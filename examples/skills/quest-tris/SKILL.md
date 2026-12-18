---
name: quest-tris
description: 유니티 Scene의 Tris 합계를 Meta Quest 권장 범위에 맞출 때 쓴다. 물체 갤러리 창으로 무거운 물체를 찾고, 줄이는 방법을 하나씩 시험해 캡처와 표로 보고한다.
---

# Quest에 맞게 Tris 맞추기

## 언제 쓰나
- "Quest에서 괜찮은지 확인해 줘", "Tris 맞춰 줘" 같은 요청을 받았을 때
- Scene에 모델을 넣거나 바꾼 뒤

## 기준
- 목표 기기는 CLAUDE.md의 "목표 기기"를 따른다.
- Meta 권장 Tris 범위: Quest 2는 75만에서 100만, Quest 3는 130만에서 180만

## 절차
1. `unity status`로 에디터가 ready인지 확인한다. ready가 아니면 멈추고 알린다.
2. Tools > 물체 갤러리 창을 연다. 메뉴는 `unity command editor invoke_menu`로 실행한다.
3. 목표 기기를 고른 상태로 창을 캡처한다. (Screenshots/now.png)
4. Tris가 많은 물체 3개의 이름과 Tris 수를 적는다.
5. 줄이는 방법을 하나씩 시험한다. 하나를 시험하면 캡처하고 바로 원래대로 돌린다.
   - 복사본 끄기: "복사본" 표시가 붙은 물체를 `unity command gameobject set_active`로 끈다. (Screenshots/copy-off.png)
   - 스캔 해상도 낮추기: 이름에 _Raw가 붙은 ScanModel의 detail을 7에서 6으로 낮춘다. `unity command component set_field`를 쓴다. (Screenshots/detail-6.png)
6. Scene은 저장하지 않는다. 어느 방법을 쓸지는 사람에게 묻는다.

## 보고
| 방법 | Tris 합계 | 판정 |
|---|---|---|
| 지금 | | |
| 복사본 끄기 | | |
| 스캔 해상도 낮추기 | | |

- 캡처 세 장과 무거운 물체 3개를 같이 보여 준다.

## 참고
- 명령의 매개변수는 `unity command <이름> --help`로 확인한다.
