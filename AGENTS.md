# scoreblacker (AGENTS.md)

Sixtar Gate STARTRAIL 판정·점수 패치 모드(`Judge Patcher`, `"1.0.0"`, `typeof(InventoryPopup.SceneDetector)`).  
Unity `2020.3.9f1` Mono x64 · MelonLoader `0.7.3.0 (net6)` · 프로젝트 타깃 `v4.7.2` 구형 csproj 기반이다.  
스팀 라이브러리 밖 수동 사본(`H:\Sixtar Gate STARTRAIL custom mode`) 대상이며, 원본 버전 및 인게임 재검증은 **미확인** 상태다.

## 핵심 불변 규칙 (Always-On Invariants)

1. **사본·버전 확인 우선:** 작업 전 설치본의 Build ID(`.acf` `buildid`) 변경 여부를 확인하고, 다르면 훅 대상 시그니처(`TryJudgeShortNote`, `OnScoreUpdated`)부터 재점검한다.
2. **구형 csproj 빌드 사용:** `scoreblacker\scoreblacker.csproj`는 `.NET Framework v4.7.2` 구형 포맷이므로 Visual Studio `msbuild`로 빌드한다.
3. **디컴파일 경로 준수:** 디컴파일본은 저장소에 없으며, Mono는 `ilspycmd`로 `Sixtar Gate STARTRAIL_Data/Managed/Assembly-CSharp.dll`을 덤프해 확인한다(Il2Cpp 시 SignatureDumper 사용).
4. **수동 패치 적용 위치 확인:** Harmony 특성/`AccessTools`가 자동 수집에 잡히지 않으므로 `OnInitializeMelon`/`OnSceneWasLoaded` 등에서 직접 패치를 등록하는지 소스를 먼저 확인한다.
5. **디버그 로그 성능 주의:** `DebugMode`(기본값 `false`) 활성화 시 대량의 로그로 성능이 저하될 수 있으며, `PauseMethodHelper.cs`는 첫 호출 실패 시 한 번만 로깅하는 규칙을 따른다.
6. **GitHub 릴리스 에셋 규칙:** GitHub 릴리스 배포 시 zip 압축 없이 빌드된 `.dll` 파일 자체를 개별 에셋으로 첨부한다(2026-12-01 사용자 지시).
7. **문서 최신화:** 인게임 동작을 검증하면 `docs/handover/`의 **미확인** 항목을 실측 내용으로 갱신한다.

## 빌드 · 테스트 · 실행

```powershell
msbuild "scoreblacker\scoreblacker.csproj" /p:Configuration=Release
```

- **빌드/배포 스크립트:** `build.bat`, `clean_build.bat` (스크립트 내부에 `Mods/` 복사 포함)
- **Debug 기본 출력:** `scoreblacker\bin\Debug\scoreblacker.dll`
- **게임 배포 경로:** `H:\Sixtar Gate STARTRAIL custom mode\Mods\` (현재 `sxtg2.dll` 존재)

## 상세 문서 라우팅 (docs/handover/)

| 문서 | 다루는 내용 |
| --- | --- |
| [environment-and-build.md](docs/handover/environment-and-build.md) | 메타데이터(원격·커밋), 게임 버전/고정 표, Mono/MelonLoader 경로, 빌드·릴리스 규칙, 체크리스트 |
| [architecture-and-hooks.md](docs/handover/architecture-and-hooks.md) | 설계 의도(Rationale) 원문 인용, Melon 특성, Harmony 확인 사항, 주요 소스 파일 목록 |
| [dead-ends.md](docs/handover/dead-ends.md) | 실패·주의사항(Dead Ends) 인용, `DebugMode`·로깅 제약, 미확인 후속 사항 |

- **기존 레포 문서:** [README.md](README.md) · [GAME_CODE_ESTIMATION.md](GAME_CODE_ESTIMATION.md) · [판정조작모드/ARCHITECTURE.md](판정조작모드/ARCHITECTURE.md) · [판정조작모드/DEVELOPMENT.md](판정조작모드/DEVELOPMENT.md) · [판정조작모드/GAME_CODE_ESTIMATION.md](판정조작모드/GAME_CODE_ESTIMATION.md) · [판정조작모드/LOCAL_MODE.md](판정조작모드/LOCAL_MODE.md) · [판정조작모드/README.md](판정조작모드/README.md)
