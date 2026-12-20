# 유니티에서 물체별 삼각형 수 확인하기

![물체 갤러리에서 카트 위의 Skull_Scan_Raw (1)을 선택한 화면](docs/object-gallery.png)

## 시연 순서

| 강의자료 | 시연 | 예제 |
|---|---|---|
| 99쪽 | [00 프로젝트 준비](guide/00-준비.txt) | [수술실 프로젝트](demo-project) (Unity 6000.3.28f1) |
| 100~101쪽 | [01 Unity CLI로 모형 끄기](guide/01-연결.txt) | [수술실 씬](demo-project/Assets/Scenes/SurgicalRoom.unity) |
| 102쪽 | [02 물체 갤러리 만들기](guide/02-창-만들기.txt) | [기본 창](answer/02-ObjectGallery.cs) |
| 103쪽 | [03 검색과 복사본 표시](guide/03-창-다듬기.txt) | [검색 기능을 추가한 창](answer/03-ObjectGallery.cs) |
| 104쪽 | [04 목표 기기와 씬 저장 규칙](guide/04-지시-파일.txt) | [CLAUDE.md](examples/CLAUDE.md) |
| 105쪽 | [05 quest-tris 스킬 설치](guide/05-스킬-만들기.txt) | [SKILL.md](examples/skills/quest-tris/SKILL.md) |
| 106~107쪽 | [06 삼각형 수 비교](guide/06-스킬로-확인.txt) | [ScanModel.cs](demo-project/Assets/Demo/ScanModel.cs) |

`[명령]`은 터미널에, `[프롬프트]`는 Claude Code나 Codex 대화창에 붙여 넣습니다.

## AI 없이 예제 코드로 실행

[기본 창](answer/02-ObjectGallery.cs)이나 [검색 기능을 추가한 창](answer/03-ObjectGallery.cs) 중 하나만 `demo-project/Assets/Editor/ObjectGallery.cs`로 복사하세요.
두 파일 모두 클래스 이름이 `ObjectGallery`라서 같이 넣으면 컴파일 오류가 납니다. 이미 만든 창이 있다면 복사하기 전에 코드를 비교하세요.

두개골과 척추 모형은 [ScanModel.cs](demo-project/Assets/Demo/ScanModel.cs)로 만듭니다. `detail` 값이 클수록 표면을 잘게 나눕니다.
갤러리 합계에는 카메라 밖 물체도 들어갑니다. Meta의 [기기별 참고 범위](https://developers.meta.com/horizon/documentation/unity/unity-perf/)는 한 프레임을 그릴 때의 삼각형 수입니다.

[지시 파일과 스킬 참고 자료](examples/README.md)
