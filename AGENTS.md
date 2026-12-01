# scoreblacker — 인수인계 문서 (AGENTS.md)

> 작성일 2026-11-15. 폴더의 코드·프로젝트 파일·기존 문서와 실제 게임 설치 폴더(Steam `.acf`, `UnityPlayer.dll`, `MelonLoader.dll`)를 읽어 정리했다.
> 이 문서 작성 시점에 인게임 재검증은 하지 않았다. **"실측"** 표시는 디스크에서 직접 읽은 값, **"미확인"**은 다음 세션에서 확인할 항목이다.

## 0. 프로젝트 개요

- **무엇인가:** Sixtar Gate STARTRAIL 판정·점수 패치 모드(Judge Patcher). 판정 분석·패치, 결과 화면 패치, 일시정지 메서드 헬퍼. 게임 코드 추정은 `GAME_CODE_ESTIMATION.md`, `판정조작모드/` 문서.
- **종류:** 게임 모드
- **최근 수정일(파일 기준):** 2026-11-05
- **git 원격:** `H:\local-repos\scoreblacker.git`
- **최근 커밋:**
  - `336b789 Add GitHub Sponsors funding configuration`
  - `9e27cf4 Initial scoreblacker import`
- **먼저 읽을 기존 문서:**
  - [GAME_CODE_ESTIMATION.md](GAME_CODE_ESTIMATION.md)
  - [README.md](README.md)
  - [판정조작모드\ARCHITECTURE.md](판정조작모드/ARCHITECTURE.md)
  - [판정조작모드\DEVELOPMENT.md](판정조작모드/DEVELOPMENT.md)
  - [판정조작모드\GAME_CODE_ESTIMATION.md](판정조작모드/GAME_CODE_ESTIMATION.md)
  - [판정조작모드\LOCAL_MODE.md](판정조작모드/LOCAL_MODE.md)
  - [판정조작모드\README.md](판정조작모드/README.md)

## 1. 게임 버전 및 고정 여부

| 게임 | 설치 경로 | AppID | Steam Build ID (실측) | AutoUpdateBehavior | .acf 읽기 전용 |
| --- | --- | --- | --- | --- | --- |
| Sixtar Gate STARTRAIL custom mode | `H:\Sixtar Gate STARTRAIL custom mode` | - | 스팀 라이브러리 밖(수동 사본) | - | - |

- 스팀 라이브러리 밖의 수동 사본이라 스팀 자동 업데이트 영향은 받지 않는다. 사본의 원본 버전은 **미확인**.

## 2. 런타임 백엔드 및 디컴파일 경로

- **Sixtar Gate STARTRAIL custom mode:** Unity / **Mono** / Unity `2020.3.9f1` / x64 (실측)
  - 설치된 MelonLoader: `0.7.3.0 (net6)` (실측)
  - 참조 어셈블리: `H:\Sixtar Gate STARTRAIL custom mode\Sixtar Gate STARTRAIL_Data\Managed\`
  - 현재 `Mods/` 내용: `sxtg2.dll`
- 모드/앱 프로젝트 `scoreblacker\scoreblacker.csproj` 타깃 프레임워크: `v4.7.2` (구형 csproj)
- 디컴파일본은 이 폴더에 없다. Mono는 `ilspycmd`로 `<Game>_Data/Managed/Assembly-CSharp.dll`을, Il2Cpp는 `MelonLoader/Il2CppAssemblies/`를 SignatureDumper로 덤프해서 본다.

## 3. 설계 의도와 우회 사유 (Rationale)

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

## 4. 핵심 훅 시그니처와 주입 파이프라인

- **Melon 특성:**
  - `"Lyrebird Studio", "Sixtar Gate STARTRAIL"`
  - `typeof(InventoryPopup.SceneDetector), "Judge Patcher", "1.0.0", "GitHub Copilot"`
- Harmony 특성/`AccessTools` 호출이 자동 수집에 잡히지 않았다. `OnInitializeMelon`/`OnSceneWasLoaded` 등에서 직접 처리하는지 소스를 확인할 것.
- **주요 소스 파일(큰 순):**
  - `scoreblacker\ScorePatchManager.cs`
  - `scoreblacker\PauseMethodHelper.cs`
  - `scoreblacker\JudgePatches.cs`
  - `scoreblacker\JudgeAnalyzer.cs`
  - `scoreblacker\SceneDetector.cs`
  - `scoreblacker\Properties\AssemblyInfo.cs`
  - `scoreblacker\ResultPatches.cs`

## 5. 시도했다가 실패한 것들 (Dead Ends)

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

## 6. 빌드 명령 및 배포 경로

- 솔루션: `scoreblacker.sln`
- `scoreblacker\scoreblacker.csproj` (구형 csproj → Visual Studio MSBuild 필요):
  ```powershell
  msbuild "scoreblacker\scoreblacker.csproj" /p:Configuration=Release
  ```
- 빌드/배포 스크립트: `build.bat`, `clean_build.bat`
- 배포는 스크립트가 처리한다: `build.bat`, `clean_build.bat` (내용에 Mods 경로 복사 포함)
- 배포 위치: `H:\Sixtar Gate STARTRAIL custom mode\Mods\`

## 7. 다음 작업자에게

- 작업 전 1절의 Build ID와 현재 설치본 `.acf`의 `buildid`를 비교한다. 다르면 훅 대상 시그니처부터 다시 확인한다.
- 인게임 동작을 확인하면 3·5절의 **미확인** 항목을 실제 내용으로 바꾼다.

## GitHub 릴리스 배포 규칙

- **GitHub 릴리스에 배포할 때는 빌드된 `.dll` 파일 자체를 릴리스 에셋으로 올린다.** zip으로 묶어 올리지 않는다.
- 여러 DLL이 필요하면 각 `.dll`을 개별 에셋으로 첨부한다. (2026-12-01 사용자 지시)
