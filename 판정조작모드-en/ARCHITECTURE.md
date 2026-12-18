[한국어](../판정조작모드/ARCHITECTURE.md) · [English](../판정조작모드-en/ARCHITECTURE.md) · [日本語](../판정조작모드-ja/ARCHITECTURE.md) · [简体中文](../판정조작모드-zh-CN/ARCHITECTURE.md)

> This is a translation of the Korean document.

# ScoreBlacker Architecture Guide

## Project Architecture Overview

ScoreBlacker is designed with a modular architecture built on top of the Harmony patching system.

```text
┌─────────────────────────────────────────────┐
│         SceneDetector (Entry Point)         │
│  - Mod initialization & patch management    │
│  - Input handling & event loop              │
└──────────────────┬──────────────────────────┘
                   │
        ┌──────────┼──────────┬──────────┐
        │          │          │          │
        ▼          ▼          ▼          ▼
    ┌────────┐ ┌─────────┐ ┌────────┐ ┌──────────┐
    │ Score  │ │ Result  │ │ Judge  │ │ UI/Other │
    │Patches │ │ Patches │ │Patches │ │ Patches  │
    └────┬───┘ └────┬────┘ └────┬───┘ └────┬─────┘
         │          │           │          │
         └──────────┼───────────┼──────────┘
                    │           │
        ┌───────────┴───────────┴──┐
        │                          │
        ▼                          ▼
   ┌─────────┐              ┌─────────────┐
   │ Harmony │              │  Game Code  │
   │ Patches │              │ (Modified)  │
   └─────────┘              └─────────────┘
```

## Core Components

### 1. `SceneDetector` (Main Module)

**Role**: Serves as the mod's entry point and coordinator

```csharp
public class SceneDetector : MelonMod
{
    // Mod initialization
    public override void OnInitializeMelon();
    
    // Frame update (input handling)
    public override void OnUpdate();
    
    // Scene load event handling
    private void OnSceneLoad(int buildIndex, string sceneName);
}
```

**Responsibilities**:
- Applies/manages Harmony patches
- Handles keyboard input (ESC, `1` key)
- Monitors scene load events
- Manages global configuration

### 2. `ScorePatches` (Score Manipulation Module)

**Role**: Hooks the game's score calculation system

```text
Game score system
  ↓ [Prefix Hook]
ScorePatches.OnScoreUpdated()
  - Judgment modification (all to Perfect)
  - Score restriction (increment by 0.01 only)
  - Direct JudgeScore field modification
  ↓ [Execute original method]
  ↓ [Postfix Hook]
UI update
```

**Key methods**:
- `AddStarlightScore`: Hooks when adding Starlight score
- `CalculateJudgeScore`: Hooks when calculating judgment score
- `OnScoreUpdated`: Hooks when updating score (core)
- Property getter hooks: `Score`, `JudgeScore`

### 3. `ResultPatches` (Result Recording Blocking Module)

**Role**: Blocks local record updates and server leaderboard submissions on the result screen

```text
ManagerResult.ComparePlayResultHighScore()
  ↓ [Prefix Hook]
ResultPatches.BlockComparePlayResultHighScore()
  - Block highScore/fullCombo/rank updates
  - Block SavePlayData call
  ↓ [Do not execute original method]

ManagerResult.PostRequestPlayResult()
  ↓ [Prefix Hook]
ResultPatches.BlockPostRequestPlayResult()
  - Block LyrebirdServer.PostUserScore call
  ↓ [Do not execute original method]
```

The current policy always blocks result saving, best-score updates, and server leaderboard submissions whenever the mod is active, without any conditional gate.

### 4. `JudgePatches` (Judgment Manipulation Module)

**Role**: Hooks the game's judgment system to change all judgments to Perfect

```text
User note input
  ↓
Game judgment system (determines Great, Good, Miss, etc.)
  ↓ [Postfix Hook]
JudgePatches.JudgeAction()
  - Force judgment to Perfect
  - Log judgment
  ↓
Pass Perfect judgment to the game score system
```

**Key methods**:
- `JudgeAction`: Hooks when executing judgment
- `JudgeDivergence`: Hooks judgment divergence handling
- `TryJudgeShortNote`: Hooks short-note judgment

### 5. Analysis Utility Classes

Tools for analyzing and understanding the game's structure:

#### `SceneAnalyzer`
- Searches for objects whose names contain `"Score"`
- Maps object hierarchy structure
- Extracts component information

#### `JudgementAnalyzer`
- Detailed analysis of the `RG_PS_Judgement` type
- Extracts fields, methods, and enum information
- Analyzes judgment counter structure

#### `ScoreTypeAnalyzer`
- Searches all score-related types
- Analyzes type hierarchy
- Analyzes method/field signatures

## Data Flow

### Score Manipulation Process

```text
1. Note judgment occurs in-game
        ↓
2. JudgePatches.JudgeAction() [Postfix]
   → Change judgment to Perfect
   → Log judgment info
        ↓
3. Game score system runs
   (calculates score using the modified judgment)
        ↓
4. ScorePatches.OnScoreUpdated() [Prefix]
   → Manipulate JudgeCounter array
     (set non-Perfect counts to 0, add all to Perfect)
   → Read JudgeScore from original score
   → Limit score increment (by 0.01 only)
   → Update LastManipulatedScore
        ↓
5. Execute original method
   (update UI with manipulated data)
```

### Result Recording Blocking Process

```text
1. Result screen ManagerResult.Start() runs
        ↓
2. ComparePlayResultHighScore(playResult) called
        ↓
3. ResultPatches.BlockComparePlayResultHighScore() [Prefix]
   → Block best-score/local save update
        ↓
4. PostRequestPlayResult() called
        ↓
5. ResultPatches.BlockPostRequestPlayResult() [Prefix]
   → Block server leaderboard submission
```

## Extension Points

### Adding a New Patch

```csharp
// 1. Create a new patch class
public class NewPatches
{
    public static void Apply(Harmony harmony)
    {
        // Define Harmony patch
        var method = AccessTools.Method(typeof(TargetClass), "TargetMethod");
        var prefix = new HarmonyMethod(typeof(NewPatches), nameof(Prefix));
        harmony.Patch(method, prefix: prefix);
    }
    
    public static bool Prefix(/* parameters */)
    {
        // Processing logic
        return true; // Execute original method
    }
}

// 2. Call from SceneDetector
private void ApplyPatches(Harmony harmony)
{
    NewPatches.Apply(harmony);
}
```

### Adding a New Analysis Tool

```csharp
public class NewAnalyzer
{
    public static void Analyze()
    {
        // Analysis logic
        MelonLogger.Msg("Analysis Result...");
    }
}

// Call on specific key press in OnUpdate
if (Input.GetKeyDown(KeyCode.F9))
{
    NewAnalyzer.Analyze();
}
```

## Patch Application Order

1. **Apply `ScorePatches`** (score manipulation)
2. **Apply `ResultPatches`** (result save / leaderboard blocking)
3. **Apply `JudgePatches`** (judgment modification)
4. **Apply other patches** (UI, widgets, etc.)

This order matters. Judgments must be modified first so that score calculation operates properly.

## Performance Considerations

### Optimized Parts
- Method lookup runs only during initialization (`O(n) → O(1)` for hooks)
- Prefix/Postfix perform only minimal logic
- Direct access used during array manipulation

### Performance Impact
- Harmony patching: ~1–2 ms per hook call (negligible)
- Analysis tools: run only on initial load
- Debug logging: slight overhead when enabled

## Debugging Guide

### Issue Diagnosis Procedure

1. **Enable `DebugMode`**
   ```csharp
   public static bool DebugMode = true;
   ```

2. **Check console logs**
   - Whether patches were applied
   - Whether method hooking succeeded
   - Processing results at each step

3. **Run analysis tools**
   ```text
   - ESC: Game state snapshot
   - F1: Scene analysis
   - F2: Judge system analysis
   ```

4. **Trace code execution**
   - Whether `OnScoreUpdated` executes
   - `JudgeCounter` array state
   - Changes in score values

## Safety and Stability

### Safe Memory Access
- Null checks when using reflection
- Exception handling with `try-catch`
- Prevent invalid offset accesses

### Game Stability
- Avoid excessive game-state mutation inside Prefix
- Allow original methods to execute (where intended)
- Log exceptions and continue safely

## Migration Guide

### When the Game Updates

1. **Check method signatures**
   - Verify whether target methods still exist
   - Check whether parameters changed

2. **Run analysis tools**
   ```text
   F2: Analyze the new method structure
   ```

3. **Update patches**
   - Fix patches for changed methods
   - Add new methods as needed

4. **Test**
   ```text
   Test features in Local Mode
   ```
