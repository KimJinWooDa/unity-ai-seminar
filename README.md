# Unity에서 물체별 삼각형 수 확인하기

![물체 갤러리에서 카트 위의 Skull_Scan_Raw (1)을 선택한 화면](docs/object-gallery.png)

## 시연 순서

Codex CLI는 `demo-project`에서 실행하세요. 04와 05에서 살펴볼 두 파일은 프로젝트에 들어 있습니다. 01에서 설치하는 Unity Pipeline은 Unity Editor에 명령을 보내는 별도 Skill입니다.

| 강의자료 | 시연 | 예제와 GIF |
|---|---|---|
| 85쪽 | [00 프로젝트 준비](guide/00-준비.txt) | [수술실 프로젝트](demo-project) (Unity 6000.3.28f1)<br>[Unity CLI 설치](docs/gif/01-install.gif) / [버전 확인](docs/gif/02-version.gif) |
| 86~89쪽 | [01 수술실 Scene 열고 모형 찾기](guide/01-연결.txt) | [수술실 Scene](demo-project/Assets/Scenes/SurgicalRoom.unity)<br>[Codex Skill 설치](docs/gif/03-codex.gif) |
| 90쪽 | [02 물체 갤러리 Editor Window 만들기](guide/02-창-만들기.txt) | [기본 Editor Window](answer/02-ObjectGallery.cs) |
| 91쪽 | [03 검색과 복사본 표시](guide/03-창-다듬기.txt) | [검색 기능을 추가한 Editor Window](answer/03-ObjectGallery.cs)<br>[카트 찾기](docs/gif/103-selection.gif) / [검색](docs/gif/109-search.gif) |
| 92쪽 | [04 목표 기기와 Scene 저장 규칙](guide/04-지시-파일.txt) | [AGENTS.md](demo-project/AGENTS.md)<br>[Quest 2와 3](docs/gif/104-quest.gif) |
| 93쪽 | [05 quest-tris 비교 절차](guide/05-스킬-만들기.txt) | [SKILL.md](demo-project/.agents/skills/quest-tris/SKILL.md)<br>[복사본 끄기](docs/gif/105-copy.gif) |
| 94~95쪽 | [06 삼각형 수 비교](guide/06-스킬로-확인.txt) | [ScanModel.cs](demo-project/Assets/Demo/ScanModel.cs)<br>[두 실험과 복원](docs/gif/107-tris.gif) |

`[명령]`은 터미널에, `[Prompt]`는 Claude Code나 Codex 대화창에 붙여 넣으세요.

## AI 없이 예제 코드로 실행

[기본 Editor Window](answer/02-ObjectGallery.cs)와 [검색 기능을 추가한 Editor Window](answer/03-ObjectGallery.cs) 중 하나만 `demo-project/Assets/Editor/ObjectGallery.cs`로 복사하세요.
두 파일의 클래스 이름이 모두 `ObjectGallery`라서 같이 넣으면 컴파일 오류가 나요. 이미 Editor Window를 만들었다면 복사하기 전에 코드를 비교하세요.

[ScanModel.cs](demo-project/Assets/Demo/ScanModel.cs)의 `detail` 값을 높일수록 두개골과 척추 모형의 표면이 더 잘게 나뉘어요.
갤러리는 Camera 밖의 물체까지 합산해요. Meta의 [기기별 참고 범위](https://developers.meta.com/horizon/documentation/unity/unity-perf/)는 한 프레임에 그리는 삼각형 수를 기준으로 봐야 해요.

[지시 파일과 Skill 참고 자료](examples/README.md)
