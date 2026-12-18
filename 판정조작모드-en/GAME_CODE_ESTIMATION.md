[한국어](../판정조작모드/GAME_CODE_ESTIMATION.md) · [English](../판정조작모드-en/GAME_CODE_ESTIMATION.md) · [日本語](../판정조작모드-ja/GAME_CODE_ESTIMATION.md) · [简体中文](../판정조작모드-zh-CN/GAME_CODE_ESTIMATION.md)

> This is a translation of the Korean document.

# Sixtar Gate STARTRAIL Game Code Estimation

This document outlines the estimated structure of the game code based on reverse engineering analysis performed for the ScoreBlacker mod.

## Table of Contents

1. [Core Type Structures](#core-type-structures)
2. [Judgment System](#judgment-system)
3. [Score System](#score-system)
4. [UI System](#ui-system)
5. [Method Signatures](#method-signatures)
6. [Data Structures](#data-structures)

---

## Core Type Structures

### 1. `RhythmGame.Play.RG_PS_Judgement`

The core class responsible for the game's judgment and score calculation.

#### Estimated Class Structure

```csharp
namespace RhythmGame.Play
{
    public class RG_PS_Judgement
    {
        // Judgment counter (Perfect, Great, Good, Miss, etc.)
        private JudgeCounter JudgeCount { get; set; }
        
        // Judgment score (float)
        private float JudgeScore { get; set; }
        
        // Final score (int, value displayed on UI)
        public int Score { get; }
        
        // Starlight score
        private float StarlightScore { get; set; }
        
        // Current combo
        private int Combo { get; set; }
        
        // Method to add score
        public void AddStarlightScore(float score);
        
        // Calculate judgment score (private)
        private void CalculateJudgeScore(float delta);
        
        // Score update callback (private)
        private void OnScoreUpdated(int score);
        
        // Execute judgment action
        public void JudgeAction();
        
        // Process judgment divergence
        public void JudgeDivergence();
        
        // Try to judge a short note
        public void TryJudgeShortNote();
        
        // Add combo (private)
        private void AddCombo(int delta);
    }
}
```

#### Main Responsibilities

- **Judgment processing**: Determines the judgment type (Perfect, Great, Good, Miss, etc.) when judging a note
- **Score calculation**: Calculates and accumulates score based on judgments
- **Combo management**: Increments/resets combo according to consecutive judgments
- **Score update**: Notifies the UI when the score changes

---

### 2. `JudgeCounter`

A data structure that stores counts per judgment type.

#### Estimated Structure

```csharp
public class JudgeCounter
{
    // Count array per judgment type
    // Index 0: Perfect
    // Index 1: Great
    // Index 2: Good
    // Index 3: Miss
    // Index 4: Fast (early judgment)
    // Index 5: Slow (late judgment)
    private int[] judgeCount;
    
    // Or may consist of individual properties:
    // public int Perfect { get; set; }
    // public int Great { get; set; }
    // public int Good { get; set; }
    // public int Miss { get; set; }
    // public int Fast { get; set; }
    // public int Slow { get; set; }
}
```

---

## Judgment System

### Judgment Type Enum

```csharp
namespace RhythmGame.Play
{
    public enum JudgeType
    {
        Perfect = 0,
        Great = 1,
        Good = 2,
        Miss = 3,
        Fast = 4,
        Slow = 5
    }
}
```

### Judgment Processing Flow

1. **Note input detected** → Calls `TryJudgeShortNote()` or a similar method
2. **Judgment calculation** → Calls `JudgeAction()` or `JudgeDivergence()`
3. **Score calculation** → Calls `CalculateJudgeScore()`
4. **Score update** → Calls `OnScoreUpdated()`
5. **UI update** → Calls `OnGetScore()` on UI widgets

---

## Score System

### Score Calculation Method

#### 1. Judgment Score Calculation (`CalculateJudgeScore`)

```csharp
private void CalculateJudgeScore(float delta)
{
    // delta: score to be added for this judgment
    // Add delta to JudgeScore
    JudgeScore += delta;
    
    // Different score multipliers may apply depending on judgment type
    // Perfect: 1.0x
    // Great: 0.8x
    // Good: 0.6x
    // Miss: 0x
}
```

#### 2. Starlight Score Addition (`AddStarlightScore`)

```csharp
public void AddStarlightScore(float score)
{
    // Add Starlight score
    StarlightScore += score;
    
    // May be reflected in the final score
    // Score = (int)(JudgeScore + StarlightScore);
}
```

#### 3. Score Update (`OnScoreUpdated`)

```csharp
private void OnScoreUpdated(int score)
{
    // score: new final score
    Score = score;
    
    // Notify UI widgets of the score change
    // Call PlayWidget.OnGetScore(score)
    // Call RG_Scoreboard.InterpolateToScore(score)
    // Call HighscoreMeter.OnGetScore(score)
}
```

### Score Field Relationships

```text
JudgeScore (float) ──┐
                     ├──> Score (int) ──> UI display
StarlightScore (float) ┘
```

- `JudgeScore`: Base score from judgments (`float`)
- `StarlightScore`: Additional bonus score (`float`)
- `Score`: Final score (`int`, displayed on UI)

---

## UI System

### 1. `RhythmGame.Play.PlayWidget`

A UI widget that displays the score during gameplay.

#### Estimated Structure

```csharp
namespace RhythmGame.Play
{
    public class PlayWidget : MonoBehaviour
    {
        // Score update callback (single parameter)
        public void OnGetScore(int score)
        {
            // Display score in UI
            // e.g., scoreText.text = score.ToString();
        }
        
        // Score update callback (score + target score)
        public void OnGetScore(int score, int targetScore)
        {
            // Display score and target score in UI
            // e.g., scoreText.text = $"{score} / {targetScore}";
        }
    }
}
```

### 2. `RG_Scoreboard`

A scoreboard UI component.

#### Estimated Structure

```csharp
public class RG_Scoreboard : MonoBehaviour
{
    // Smoothly interpolate and display the score
    public void InterpolateToScore(int targetScore)
    {
        // Smoothly transition from the currently displayed score to targetScore
        // Animated using a coroutine or DOTween, etc.
    }
}
```

### 3. `RhythmGame.Play.HighscoreMeter`

A highscore meter UI component.

#### Estimated Structure

```csharp
namespace RhythmGame.Play
{
    public class HighscoreMeter : MonoBehaviour
    {
        // Update highscore
        public void OnGetScore(int score)
        {
            // Update the highscore meter bar
            // e.g., meter.fillAmount = (float)score / maxScore;
        }
    }
}
```

### 4. `RhythmGame.Play.RG_PS_Pause`

A class that manages the pause UI.

#### Estimated Structure

```csharp
namespace RhythmGame.Play
{
    public class RG_PS_Pause : MonoBehaviour
    {
        // Show pause UI
        public void Show(int curScore, float startFinishRatio)
        {
            // curScore: current score
            // startFinishRatio: start/finish progress ratio (0.0 ~ 1.0)
            // Activate pause menu UI
        }
        
        // Start pause UI (animations, etc.)
        public void Start()
        {
            // Start pause animation
        }
        
        // Close pause UI
        public void Close()
        {
            // Deactivate pause menu UI
            // Resume game
        }
    }
}
```

---

## Method Signatures

### `RG_PS_Judgement` Class

| Method | Access | Return Type | Parameters | Description |
|--------|--------|-------------|------------|-------------|
| `AddStarlightScore` | public | void | `float score` | Adds Starlight score |
| `CalculateJudgeScore` | private | void | `float delta` | Calculates judgment score |
| `OnScoreUpdated` | private | void | `int score` | Score update callback |
| `JudgeAction` | public | void | - | Executes judgment action |
| `JudgeDivergence` | public | void | - | Processes judgment divergence |
| `TryJudgeShortNote` | public | void | - | Attempts short-note judgment |
| `AddCombo` | private | void | `int delta` | Adds combo |

### UI Widget Classes

| Class | Method | Access | Return Type | Parameters | Description |
|-------|--------|--------|-------------|------------|-------------|
| `PlayWidget` | `OnGetScore` | public | void | `int score` | Score update (single) |
| `PlayWidget` | `OnGetScore` | public | void | `int score, int targetScore` | Score update (dual) |
| `RG_Scoreboard` | `InterpolateToScore` | public | void | `int score` | Score interpolation animation |
| `HighscoreMeter` | `OnGetScore` | public | void | `int score` | Highscore update |
| `RG_PS_Pause` | `Show` | public | void | `int curScore, float startFinishRatio` | Shows pause UI |
| `RG_PS_Pause` | `Start` | public | void | - | Starts pause UI |
| `RG_PS_Pause` | `Close` | public | void | - | Closes pause UI |

---

## Data Structures

### `JudgeCounter` Structure

```csharp
public class JudgeCounter
{
    // Count array per judgment type
    // Index mapping:
    // [0] = Perfect
    // [1] = Great
    // [2] = Good
    // [3] = Miss
    // [4] = Fast
    // [5] = Slow
    private int[] judgeCount;
    
    // Or as properties:
    // public int Perfect { get; set; }
    // public int Great { get; set; }
    // public int Good { get; set; }
    // public int Miss { get; set; }
    // public int Fast { get; set; }
    // public int Slow { get; set; }
}
```

### `RG_PS_Judgement` Fields/Properties

| Name | Type | Access | Description |
|------|------|--------|-------------|
| `JudgeCount` | `JudgeCounter` | private | Judgment counter |
| `JudgeScore` | `float` | private | Judgment score |
| `Score` | `int` | public (getter only) | Final score |
| `StarlightScore` | `float` | private | Starlight score |
| `Combo` | `int` | private | Current combo |

---

## Score Calculation Flow

```text
Note input
    ↓
TryJudgeShortNote() / JudgeAction()
    ↓
Determine judgment type (Perfect/Great/Good/Miss)
    ↓
Update JudgeCounter (judgeCount[type]++)
    ↓
Call CalculateJudgeScore(delta)
    ↓
JudgeScore += delta
    ↓
Call OnScoreUpdated(Score)
    ↓
Score = (int)JudgeScore (or Score = (int)(JudgeScore + StarlightScore))
    ↓
UI updates:
  - PlayWidget.OnGetScore(Score)
  - RG_Scoreboard.InterpolateToScore(Score)
  - HighscoreMeter.OnGetScore(Score)
```

---

## Basis of Estimation

The estimates in this document are based on the following evidence:

1. **Reflection analysis**: Type structure inspection of `Assembly-CSharp.dll` via `JudgementAnalyzer` and `ScoreTypeAnalyzer`
2. **Method hooking**: Verification of actual invoked method signatures through Harmony patches
3. **Field access**: Data structure estimation by reading/writing fields via reflection
4. **Logging analysis**: Flow tracing from logs output in debug mode

---

## Notes & Caveats

- This document is an **estimation** and may differ from the actual game code.
- Structures may change when the game is updated.
- Some methods or fields may be `private`, making it difficult to verify their exact structure.
- The actual implementation may use Unity coroutines, event systems, and similar mechanisms.

---

## References

- ScoreBlacker mod source code
- MelonLoader log output
- Harmony patch analysis results
