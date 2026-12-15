# 설계 의도 · 핵심 훅 및 주입 파이프라인 (scoreblacker)

## 1. 설계 의도와 우회 사유 (Rationale)

코드 주석과 기존 문서에서 작성자가 남긴 의도·주의 문장을 그대로 옮겼다(파일:줄).

- `GAME_CODE_ESTIMATION.md:7` — [핵심 타입 구조](#핵심-타입-구조)
- `GAME_CODE_ESTIMATION.md:20` — 게임의 판정 및 스코어 계산을 담당하는 핵심 클래스입니다.
- `GAME_CODE_ESTIMATION.md:128` — 노트 입력 감지** → `TryJudgeShortNote()` 또는 유사한 메서드 호출
- `README.md:53` — `OnScoreUpdated`: 점수 업데이트 메서드 후킹 (핵심 로직)
- `README.md:65` — `TryJudgeShortNote`: 짧은 노트 판정 메서드 후킹
- `README.md:178` — `TryJudgeShortNote()`
- `README.md:215` — 이 프로젝트는 교육 및 연구 목적으로 제작되었습니다.
- `판정조작모드\ARCHITECTURE.md:5` — ScoreBlacker는 Harmony 패칭 시스템을 기반으로 한 모듈식 아키텍처로 설계되었습니다.
- `scoreblacker\JudgePatches.cs:187` — TryJudgeShortNote 후킹
- `scoreblacker\ScorePatchManager.cs:75` — TryJudgeShortNote 후킹

## 2. 핵심 훅 시그니처와 주입 파이프라인

- **Melon 특성:**
  - `"Lyrebird Studio", "Sixtar Gate STARTRAIL"`
  - `typeof(InventoryPopup.SceneDetector), "Judge Patcher", "1.0.0", "GitHub Copilot"`
- Harmony 특성/`AccessTools` 호출이 자동 수집에 잡히지 않았다. `OnInitializeMelon`/`OnSceneWasLoaded` 등에서 직접 처리하는지 소스를 확인할 것. (**미확인**)
- **주요 소스 파일(큰 순):**
  - `scoreblacker\ScorePatchManager.cs`
  - `scoreblacker\PauseMethodHelper.cs`
  - `scoreblacker\JudgePatches.cs`
  - `scoreblacker\JudgeAnalyzer.cs`
  - `scoreblacker\SceneDetector.cs`
  - `scoreblacker\Properties\AssemblyInfo.cs`
  - `scoreblacker\ResultPatches.cs`
