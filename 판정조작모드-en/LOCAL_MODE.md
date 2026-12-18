[한국어](../판정조작모드/LOCAL_MODE.md) · [English](../판정조작모드-en/LOCAL_MODE.md) · [日本語](../판정조작모드-ja/LOCAL_MODE.md) · [简体中文](../판정조작모드-zh-CN/LOCAL_MODE.md)

> This is a translation of the Korean document.

# Local Mode

## Overview

Local Mode supports local testing and offline play environments for the ScoreBlacker mod. It lets you run the game offline and safely test the mod's features.

## Key Features

### 1. Offline Environment
- Can run the game without an internet connection
- Blocks network requests
- Uses local data only

### 2. Testing Features
- Safe testing of the mod's score manipulation features
- Judgment system analysis and verification
- Keyboard shortcut verification

### 3. Development Convenience
- Fast iterative testing
- Debug log output
- Console logging of analysis data

## Configuration and Activation

### How to Enable Local Mode

1. Set the `UseLocalMode` flag in `SceneDetector.cs`:
```csharp
private static bool UseLocalMode = true;
```

2. Adjust the required configuration variables:
```csharp
public static float ScoreMultiplier = 1.0f;        // Score multiplier
public static float AdditionalScore = 0.0f;        // Additional score
public static bool DebugMode = true;               // Enable debug mode
```

### Behavior in Local Mode

- **Judgment handling**: Operates the same as normal mode
- **Score manipulation**: Enables score manipulation for testing purposes
- **Debug output**: Prints all analysis information to the console
- **Network**: Simulates server communication (optional)

## Use Cases

### 1. Testing the Score System
```text
Test with various score values in Local Mode
→ Verify that score manipulation works properly
```

### 2. Analyzing the Judgment System
```text
Analyze the game's judgment logic
→ Verify handling of Perfect, Great, Good, Miss, etc.
```

### 3. Testing UI Integration
```text
Check UI updates such as scoreboard, combo, and highscore meter
→ Verify that all UI elements stay synchronized properly
```

## Local Mode vs. Online Mode

| Item | Local Mode | Online Mode |
|------|------------|-------------|
| Network | Not required | Required |
| Score submission | Not supported | Supported |
| Testing use | ✓ | ✗ |
| Actual play | ✗ | ✓ |
| Debug logs | Enabled | Optional |

## Notes & Caveats

1. **Scores in Local Mode are not submitted to the server.**
2. **Switch back to Online Mode before actual online play.**
3. **Debug logs can affect performance, so enable them only when needed.**

## Supported Features

### Supported in Local Mode
- ✓ Score manipulation
- ✓ Forced judgment conversion
- ✓ Keyboard shortcuts
- ✓ Analysis and logging
- ✓ Pause control

### Not Supported in Local Mode
- ✗ Score leaderboard submission
- ✗ Achievement synchronization
- ✗ Multiplayer features
- ✗ Online leaderboards

## Troubleshooting

### When Local Mode Does Not Work

1. Confirm that the `UseLocalMode` flag is set to `true`
2. Check the console log for error messages
3. Enable `DebugMode` to inspect detailed logs
4. Restart the game and test again

### When Score Manipulation Does Not Work

1. Check `ScoreMultiplier` and `AdditionalScore` values
2. Verify that the judgment system is working properly (whether judgments become Perfect)
3. Verify that the score patches were applied correctly
