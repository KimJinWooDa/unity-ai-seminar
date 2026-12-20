# 유니티에서 물체별 삼각형 수 확인하기

4교시에는 제가 유니티에서 물체 갤러리를 만드는 과정을 보여 드립니다. 수술실에 있는 물체를 삼각형 수(Tris)가 많은 순서대로 볼 수 있는 편집 창입니다.
내시경과 컵 잡기는 앞 시간의 시연 예제입니다. [이 프로젝트](demo-project)에는 수술실 씬만 들어 있습니다.

나중에 직접 해 보실 분은 [00 준비](guide/00-준비.txt)부터 보시면 됩니다. 프로젝트를 받는 방법과 Unity 6000.3.28f1, Claude Code 또는 Codex CLI 설치 방법을 적어 두었습니다.

![물체 갤러리에서 카트 위의 Skull_Scan_Raw (1)을 선택한 화면](docs/object-gallery.png)

## 시연 순서

`[명령]`은 터미널에, `[프롬프트]`는 Claude Code나 Codex 대화창에 붙여 넣습니다.

| 안내 | 시연 내용 |
|---|---|
| [01 연결](guide/01-연결.txt) | 카트 위 모형을 껐다가 다시 켜고 전후 화면을 비교합니다. |
| [02 창 만들기](guide/02-창-만들기.txt) | 카드를 누르면 해당 물체를 가까이 볼 수 있게 만듭니다. |
| [03 창 다듬기](guide/03-창-다듬기.txt) | 이름으로 검색하고 두개골 모형 두 개 중 복사본을 찾습니다. |
| [04 지시 파일](guide/04-지시-파일.txt) | [지시 파일](examples/CLAUDE.md)에 목표 기기와 씬 저장 규칙을 적습니다. |
| [05 스킬 만들기](guide/05-스킬-만들기.txt) | 두 실험의 순서를 적은 [스킬](examples/skills/quest-tris/SKILL.md)을 프로젝트에 복사합니다. |
| [06 스킬로 확인](guide/06-스킬로-확인.txt) | 카트 위 모형을 껐을 때와 세 모형의 `detail`을 낮췄을 때의 삼각형 수를 비교합니다. |

## 예제 코드로 따라 하기

AI 없이 따라 하려면 [기본 창](answer/02-ObjectGallery.cs)이나 [검색 기능을 추가한 창](answer/03-ObjectGallery.cs) 중 하나만 `demo-project/Assets/Editor/ObjectGallery.cs`로 복사하세요.
두 파일 모두 클래스 이름이 `ObjectGallery`라서 같이 넣으면 컴파일 오류가 납니다. 이미 만든 창이 있다면 복사하기 전에 코드를 비교하세요.

두개골과 척추 모형은 [ScanModel.cs](demo-project/Assets/Demo/ScanModel.cs)로 만듭니다. `detail` 값이 클수록 표면을 잘게 나눕니다.
갤러리 합계에는 카메라 밖 물체도 들어갑니다. Meta의 [기기별 참고 범위](https://developers.meta.com/horizon/documentation/unity/unity-perf/)는 한 프레임을 그릴 때의 삼각형 수입니다.

[지시 파일과 스킬 참고 자료](examples/README.md)
