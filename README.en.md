[한국어](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [简体中文](README.zh-CN.md)

> This is a translation of the Korean README. Linked documents are written in Korean.

# ScoreBlacker

A MelonLoader mod for the game Sixtar Gate: STARTRAIL — a tool that analyzes and manipulates the score system.

## Overview

This mod uses Harmony patches to hook the game's score calculation system, manipulates the score in limited increments (0.01 at a time), and forces every judgment to Perfect.

## Features

### 1. Score manipulation
- **Limited score increase**: limits the original score increase so that the score only rises by 0.01 at a time
- **Forced judgment change**: automatically changes every judgment (Great, Good, Miss, etc.) to Perfect
- **Direct score field modification**: overwrites the JudgeScore and Score properties and related fields with the manipulated value

### 2. Blocking result records
- **Blocking best/local saves**: blocks `ManagerResult.ComparePlayResultHighScore` to prevent updates to the high score, full combo and best rank, as well as calls to `SavePlayData`
- **Blocking server leaderboard submission**: blocks `ManagerResult.PostRequestPlayResult` to prevent calls to `LyrebirdServer.PostUserScore`
- **Global blocking policy**: the current version has no conditional gate; while the mod is active, it always blocks result saving and leaderboard submission

### 3. Scene analysis
- **Play scene analysis**: automatically finds and prints score-related objects when the "Play" scene loads
- **Type analysis**: automatically finds score-related types, methods and fields in Assembly-CSharp.dll
- **Judgment system analysis**: detailed analysis of the RG_PS_Judgement type (fields, methods, judgment type enum)

### 4. Keyboard shortcuts
- **ESC once**: forcibly calls the `RG_PS_Pause.Show()` and `Start()` methods
- **ESC twice** (within 0.5 seconds): forcibly calls the `RG_PS_Pause.Close()` method
- **1 key**: forcibly calls the `Show()` and `Start()` methods

### 5. Local Mode
- **Offline play**: the game can run without an internet connection
- **Test environment**: an isolated environment for testing mod features safely
- **Debug mode**: logs every change in detail for analysis
- **Development convenience**: quick iterative testing and feature verification

For details, see the [Local Mode guide](판정조작모드/LOCAL_MODE.md).

## Project structure

### Core classes

#### `SceneDetector.cs` (main mod)
- MelonLoader mod entry point
- Applies and manages Harmony patches
- Handles keyboard input (ESC, 1 key)
- Handles scene load events
- Manages score manipulation settings (`ScoreMultiplier`, `AdditionalScore`, `DebugMode`)

#### `ScorePatches.cs` (score patches)
- `AddStarlightScore`: hooks the method that adds Starlight score
- `CalculateJudgeScore`: hooks the judgment score calculation method
- `OnScoreUpdated`: hooks the score update method (core logic)
  - Forces the judgment to Perfect
  - Limits the score so it only rises by 0.01 at a time
  - Directly modifies the JudgeScore field
- Hooks the `Score` / `JudgeScore` property getters
- `AddCombo`: hooks the combo add method

#### `JudgePatches.cs` (judgment patches)
- `JudgeAction`: hooks the judgment action method
  - Changes every judgment to Perfect in the Postfix
  - Logs judgment information
- `JudgeDivergence`: hooks the judgment branching method
- `TryJudgeShortNote`: hooks the short note judgment method

#### `WidgetPatches.cs` (UI widget patches)
- `PlayWidget.OnGetScore`: hooks when the score is displayed in the UI
- `RG_Scoreboard.InterpolateToScore`: hooks scoreboard score interpolation
- `HighscoreMeter.OnGetScore`: hooks the high score meter score
- Generic hook methods:
  - `GenericIntPrefix`: hooks methods with one int parameter
  - `GenericFloatPrefix`: hooks methods with one float parameter
  - `GenericInt2Prefix`: hooks methods with two int parameters
  - `GenericFloat2Prefix`: hooks methods with two float parameters

#### `ResultPatches.cs` (blocking result records)
- `ManagerResult.ComparePlayResultHighScore`: blocks best score, full combo and best rank updates and local saving
- `ManagerResult.PostRequestPlayResult`: blocks server leaderboard submission
- Logs when blocking:
  - `[결과 차단] 베스트/로컬 저장 갱신을 차단했습니다.` ("[Result blocked] Blocked best/local save update.")
  - `[결과 차단] 서버 랭킹 제출을 차단했습니다.` ("[Result blocked] Blocked server leaderboard submission.")

### Analysis utility classes

#### `SceneAnalyzer.cs`
- Recursively searches the play scene for objects whose names contain "Score"
- Prints object paths and component information
- Calls the other Analyzers to perform detailed analysis

#### `JudgementAnalyzer.cs`
- Detailed analysis of the `RG_PS_Judgement` type:
  - Prints all fields
  - Detailed analysis of score-related methods
  - Detailed analysis of judgment-related methods
  - Analysis of the JudgeCounter type
  - Analysis of the judgment type enum (Perfect, Great, Good, etc.)

#### `ScoreTypeAnalyzer.cs`
- Searches for all types whose names contain "Score"
- Searches for score management types (Manager, Judgement, etc.)
- Prints the types' methods, fields and properties

#### `PauseButtonsAnalyzer.cs`
- Analyzes the `RhythmGame.Play.PauseButtons` type
- Searches for and analyzes Pause UI types

## How it works

### 1. Initialization
1. Harmony patches are applied in `SceneDetector.OnInitializeMelon()`
2. `ApplyScorePatches()` automatically finds and hooks score-related methods
3. Generic score method search (`ApplyGenericScorePatches`)

### 2. Score manipulation logic
1. **OnScoreUpdated Prefix**:
   - Sets every non-Perfect judgment in JudgeCounter's judgeCount array to 0
   - Adds all judgments to the Perfect index (0)
   - Reads the original score from the JudgeScore field
   - If the original score increased by 0.1 or more, increases `LastManipulatedScore` by 0.01
   - Replaces the `__0` parameter with the manipulated value
   - Directly modifies the JudgeScore field

2. **OnScoreUpdated Postfix**:
   - Checks whether the JudgeScore field has reverted to the original value
   - Modifies it again with the manipulated value
   - Also modifies other Score-related fields

3. **Property getter hooks**:
   - Returns the manipulated value when the `Score` / `JudgeScore` properties are read

### 3. Forced judgment change
- In the `JudgeAction` Postfix and the `OnScoreUpdated` Prefix:
  - Reads JudgeCounter's `judgeCount` array
  - Sets every value at index 1 or higher (non-Perfect judgments) to 0
  - Adds all judgments to index 0 (Perfect)

### 4. Generic method hooking
- Searches every type in Assembly-CSharp.dll
- Automatically hooks methods whose name contains "Score" or that have a parameter whose name contains "score"
- Picks the appropriate generic hook method based on the parameter type (int/float)

## Configuration

### `SceneDetector` static fields
- `ScoreMultiplier` (float): score multiplier (default: 1.0f)
- `AdditionalScore` (float): additional score (default: 0.0f)
- `DebugMode` (bool): whether debug mode is enabled (default: false)
- `LastManipulatedScore` (float): tracks the manipulated score (increases by 0.01)

## Build

### Requirements
- Visual Studio 2022 (MSBuild)
- .NET Framework 4.7.2
- MelonLoader (must be installed in the game installation folder)
- Harmony (bundled with MelonLoader)

### How to build
1. **Normal build**: run `build.bat`
2. **Clean build**: run `clean_build.bat`

Build output: `scoreblacker\bin\Debug\scoreblacker.dll`

### Installation
1. Copy the built `scoreblacker.dll` to the game's `Mods` folder
2. MelonLoader loads it automatically when the game starts

## List of hooked methods

### RG_PS_Judgement class
- `AddStarlightScore(float)`
- `CalculateJudgeScore(float)` (private)
- `OnScoreUpdated(int)` (private)
- `AddCombo(int)` (private)
- `JudgeAction()`
- `JudgeDivergence()`
- `TryJudgeShortNote()`
- `Score` property getter
- `JudgeScore` property getter

### UI widget classes
- `PlayWidget.OnGetScore(int)`
- `PlayWidget.OnGetScore(int, int)`
- `RG_Scoreboard.InterpolateToScore(int)`
- `HighscoreMeter.OnGetScore(int)`

### Result classes
- `ManagerResult.ComparePlayResultHighScore(PlayResult)`
- `ManagerResult.PostRequestPlayResult()`

### Generic hooks
- Automatically finds and hooks every score-related method in Assembly-CSharp.dll

## Logging

### Debug mode (`DebugMode = true`)
- Logs every call to a hooked method
- Score change history
- Judgment information
- Field modification history

### Quiet mode (`DebugMode = false`, default)
- Logs only core actions
- Minimal logging to avoid spam

## Notes

1. **Game version compatibility**: the type structure of Assembly-CSharp.dll may change when the game updates
2. **Record blocking policy**: while active, the current mod always blocks result saving, best score updates and server leaderboard submission
3. **Debug mode**: when enabled, a large amount of log output can affect performance

## License

This project was made for educational and research purposes.

## Further documentation

For more detailed information about this project, see the following documents:

- **[Local Mode guide](판정조작모드/LOCAL_MODE.md)**: Local Mode setup, usage and how to play offline
- **[Architecture guide](판정조작모드/ARCHITECTURE.md)**: project structure, data flow, extension points, performance considerations
- **[Development guide](판정조작모드/DEVELOPMENT.md)**: development environment setup, build process, Harmony patching methodology, debugging techniques
- **[Game code estimation](판정조작모드/GAME_CODE_ESTIMATION.md)**: reverse engineering analysis of the game code, type structure, method signatures
