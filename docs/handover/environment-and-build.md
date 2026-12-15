# 환경 · 버전 · 빌드 및 배포 (scoreblacker)

> 기준일: 2026-11-15 (디스크의 코드·프로젝트 파일·기존 문서·실제 게임 설치 폴더 기반 정리, 인게임 재검증 미실시).  
> **"실측"**은 디스크에서 직접 읽은 값, **"미확인"**은 다음 세션에서 확인할 항목이다.

## 프로젝트 메타데이터

- **무엇인가:** Sixtar Gate STARTRAIL 판정·점수 패치 모드(Judge Patcher). 판정 분석·패치, 결과 화면 패치, 일시정지 메서드 헬퍼. 게임 코드 추정은 [GAME_CODE_ESTIMATION.md](../../GAME_CODE_ESTIMATION.md), `판정조작모드/` 문서 참조.
- **종류:** 게임 모드
- **최근 수정일(파일 기준):** 2026-11-05
- **git 원격:** `H:\local-repos\scoreblacker.git`
- **최근 커밋:**
  - `336b789 Add GitHub Sponsors funding configuration`
  - `9e27cf4 Initial scoreblacker import`
- **먼저 읽을 기존 문서:**
  - [GAME_CODE_ESTIMATION.md](../../GAME_CODE_ESTIMATION.md)
  - [README.md](../../README.md)
  - [판정조작모드/ARCHITECTURE.md](../../판정조작모드/ARCHITECTURE.md)
  - [판정조작모드/DEVELOPMENT.md](../../판정조작모드/DEVELOPMENT.md)
  - [판정조작모드/GAME_CODE_ESTIMATION.md](../../판정조작모드/GAME_CODE_ESTIMATION.md)
  - [판정조작모드/LOCAL_MODE.md](../../판정조작모드/LOCAL_MODE.md)
  - [판정조작모드/README.md](../../판정조작모드/README.md)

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

## 3. 빌드 명령 및 배포 경로

- 솔루션: `scoreblacker.sln`
- `scoreblacker\scoreblacker.csproj` (구형 csproj → Visual Studio MSBuild 필요):
  ```powershell
  msbuild "scoreblacker\scoreblacker.csproj" /p:Configuration=Release
  ```
- 빌드/배포 스크립트: `build.bat`, `clean_build.bat`
- 배포는 스크립트가 처리한다: `build.bat`, `clean_build.bat` (내용에 `Mods` 경로 복사 포함)
- 배포 위치: `H:\Sixtar Gate STARTRAIL custom mode\Mods\`

## 4. GitHub 릴리스 배포 규칙

- **GitHub 릴리스에 배포할 때는 빌드된 `.dll` 파일 자체를 릴리스 에셋으로 올린다.** zip으로 묶어 올리지 않는다.
- 여러 DLL이 필요하면 각 `.dll`을 개별 에셋으로 첨부한다. (2026-12-01 사용자 지시)

## 5. 다음 작업자 체크리스트

- 작업 전 1절의 Build ID와 현재 설치본 `.acf`의 `buildid`를 비교한다. 다르면 훅 대상 시그니처부터 다시 확인한다.
- 인게임 동작을 확인하면 [architecture-and-hooks.md](architecture-and-hooks.md) 및 [dead-ends.md](dead-ends.md)의 **미확인** 항목을 실제 내용으로 바꾼다.
