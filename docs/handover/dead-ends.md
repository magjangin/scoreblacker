# 시도했다가 실패한 것들 · 주의사항 (Dead Ends)

코드 주석과 기존 문서에서 실패·크래시·금지 관련 문장을 그대로 옮겼다(파일:줄). 같은 방법을 다시 시도하기 전에 해당 위치를 읽을 것.

- `GAME_CODE_ESTIMATION.md:406` — 로깅 분석**: 디버그 모드에서 출력되는 로그를 통한 동작 흐름 파악
- `README.md:34` — 디버그 모드**: 모든 변경사항을 상세히 로깅하여 분석 가능
- `README.md:48` — 스코어 조작 설정 관리 (`ScoreMultiplier`, `AdditionalScore`, `DebugMode`)
- `README.md:148` — `DebugMode` (bool): 디버그 모드 활성화 여부 (기본값: false)
- `README.md:163` — 빌드 출력: `scoreblacker\bin\Debug\scoreblacker.dll`
- `README.md:197` — 디버그 모드 (`DebugMode = true`)
- `README.md:203` — 조용한 모드 (`DebugMode = false`, 기본값)
- `README.md:211` — 디버그 모드**: 활성화 시 대량의 로그가 출력되어 성능에 영향을 줄 수 있음
- `scoreblacker\PauseMethodHelper.cs:55` — 첫 번째 호출 실패 시 한 번만 로그

## 후속 확인 사항 (미확인)

- 인게임 재검증이 아직 수행되지 않았으므로, 실제 동작 확인 후 위 항목의 **미확인** 사항과 실제 크래시/실패 사례를 보완한다.
