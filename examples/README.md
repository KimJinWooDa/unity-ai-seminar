# 지시 파일과 스킬

[CLAUDE.md](CLAUDE.md)에는 목표 기기인 Meta Quest 2와 씬 저장 규칙을 적었습니다. [04 지시 파일](../guide/04-지시-파일.txt)에서 이 파일을 `demo-project`에 복사할 때 Codex CLI를 쓴다면 이름을 `AGENTS.md`로 바꿉니다.

[quest-tris/SKILL.md](skills/quest-tris/SKILL.md)에는 두 실험을 어떤 순서로 하고 값을 어떻게 되돌릴지 적었습니다. [05 스킬 만들기](../guide/05-스킬-만들기.txt)에서 파일을 복사했다면 `demo-project`에서 Claude Code나 Codex를 다시 실행한 뒤 [06 스킬로 확인](../guide/06-스킬로-확인.txt)의 비교 요청을 입력하세요.

## 참고 자료

| 내용 | 문서 |
|---|---|
| `/init`으로 지시 파일 초안 만들기 | [Claude Code](https://code.claude.com/docs/en/memory), [Codex](https://developers.openai.com/codex/cli/slash-commands/) |
| 프로젝트 지시 파일을 읽는 순서 | [AGENTS.md](https://agents.md/), [Codex의 적용 순서](https://developers.openai.com/codex/guides/agents-md/) |
| 스킬 저장 위치와 직접 호출하는 방법 | [Claude Code](https://code.claude.com/docs/en/skills), [Codex CLI](https://developers.openai.com/codex/skills/) |
| 유니티 에디터에 명령 보내기 | [Unity Pipeline](https://docs.unity.com/en-us/unity-cli/unity-pipeline/unity-pipeline-package), [열린 씬 목록 조회](https://docs.unity3d.com/Packages/com.unity.pipeline@1.1/manual/commands/scenes.html#scene-list_open) |

## 강의에서 소개한 도구

| 도구 | 라이선스 |
|---|---|
| [Anthropic의 skill-creator](https://github.com/anthropics/skills/tree/main/skills/skill-creator) | [Apache 2.0](https://github.com/anthropics/skills/blob/main/skills/skill-creator/LICENSE.txt) |
| [Superpowers의 brainstorming](https://github.com/obra/superpowers/tree/main/skills/brainstorming) | [MIT](https://github.com/obra/superpowers/blob/main/LICENSE) |
| [유니티 공식 unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin) | [Unity Companion License](https://github.com/Unity-Technologies/unity-agent-plugin/blob/main/LICENSE.md) |
