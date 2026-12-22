---
name: unity-meta-check
description: Unity 에셋을 옮기거나 Git으로 공유하기 전에 Assets 안에서 빠진 .meta 파일, 짝이 없는 .meta 파일, 중복 GUID를 찾을 때 사용한다.
---

# 에셋과 .meta 파일 대조하기

Unity가 에셋을 가져오면 파일과 폴더 옆에 `.meta`가 생기고, 다른 에셋은 여기에 기록된 GUID로 해당 파일이나 폴더를 참조한다.

1. 검사할 프로젝트의 `Assets` 경로를 확인하고, Unity가 파일을 가져오는 중이면 작업이 끝날 때까지 기다린다.
2. `Assets` 폴더를 인수로 넘겨 Python 3으로 [scripts/check_meta.py](scripts/check_meta.py)를 실행한다. 아래는 Codex용 스킬을 프로젝트 루트에서 실행하는 예로, Claude Code에서는 경로의 `.agents`를 `.claude`로 바꾼다.

```sh
python .agents/skills/unity-meta-check/scripts/check_meta.py Assets
```

3. 결과에 나온 경로를 Git 변경 목록과 대조하고, 이동한 에셋에 새 GUID가 생겼다면 이전 경로의 `.meta`와 비교한다. 짝이 없는 폴더 메타 파일은 Git에서 빈 폴더가 빠진 경우도 있다.
4. 문제별로 경로와 확인한 원인을 보고한다. 원본을 확인하기 전에 GUID를 바꾸거나 파일을 삭제하지 않는다.

종료 코드 0은 후보 없음, 1은 확인할 파일 있음, 2는 입력 또는 읽기 오류다. 검사 대상은 디스크에 있는 파일이며 제외되는 경로는 `--help`에서 확인한다. Git에 추가했는지, Scene과 Prefab의 참조가 실제로 연결되는지는 별도로 확인한다.
