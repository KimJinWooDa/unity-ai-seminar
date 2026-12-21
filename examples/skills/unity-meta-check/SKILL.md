---
name: unity-meta-check
description: Unity 에셋을 옮기거나 Git으로 공유하기 전에 Assets 안에서 빠진 .meta 파일, 짝이 없는 .meta 파일, 중복 GUID를 찾을 때 사용한다.
---

# 에셋과 .meta 파일 대조하기

Unity가 에셋을 가져오면 파일과 폴더 옆에 `.meta`가 생긴다. 이 파일의 GUID로 다른 에셋이 대상을 참조한다.

1. 검사할 프로젝트의 `Assets` 경로를 확인한다. Unity가 아직 파일을 가져오는 중이면 완료를 기다린다.
2. Python 3으로 이 스킬의 [scripts/check_meta.py](scripts/check_meta.py)를 실행한다. 인수는 `Assets` 폴더다. 아래는 Codex용으로 설치한 뒤 프로젝트 루트에서 실행하는 예다. Claude Code로 설치한 경우 경로의 `.agents`를 `.claude`로 바꾼다.

```sh
python .agents/skills/unity-meta-check/scripts/check_meta.py Assets
```

3. 결과에 나온 경로를 Git 변경 목록과 대조한다. 이동한 에셋에 새 GUID가 생겼다면 이전 경로의 `.meta`와 비교한다. 짝이 없는 폴더 메타 파일은 Git에서 빈 폴더가 빠진 경우도 있다.
4. 문제별로 경로와 확인한 원인을 보고한다. 원본을 확인하기 전에 GUID를 바꾸거나 파일을 삭제하지 않는다.

종료 코드 0은 후보 없음, 1은 확인할 파일 있음, 2는 입력 또는 읽기 오류다. 이 검사는 디스크에 있는 파일을 대상으로 한다. 검사에서 빠지는 경로는 `--help`에서 확인한다. Git에 추가했는지, Scene과 Prefab의 참조가 실제로 연결되는지는 별도로 확인한다.
