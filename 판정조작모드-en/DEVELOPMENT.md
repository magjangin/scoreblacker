[한국어](../판정조작모드/DEVELOPMENT.md) · [English](../판정조작모드-en/DEVELOPMENT.md) · [日本語](../판정조작모드-ja/DEVELOPMENT.md) · [简体中文](../판정조작모드-zh-CN/DEVELOPMENT.md)

> This is a translation of the Korean document.

# ScoreBlacker Development Guide

## Development Environment Setup

### Prerequisites

1. **Visual Studio 2019 or later**
   - Supports C# 7.3 or later
   - .NET Framework 4.7.2

2. **MelonLoader**
   - Base platform for ScoreBlacker
   - Provides game mod loading and Harmony patching support
   - [MelonLoader Official Site](https://melonwiki.xyz/)

3. **Harmony Library**
   - Bundled with MelonLoader
   - Supports IL-level method patching

4. **Sixtar Gate STARTRAIL**
   - Target game
   - Should be updated to the latest version

### Environment Setup Steps

```text
1. Clone/download the project
2. Open scoreblacker.sln (in Visual Studio)
3. Restore packages
4. Select build configuration (Debug/Release)
5. Compile and generate DLL
6. Deploy to the MelonLoader Mods folder
7. Launch the game and test
```

## Build Process

### Build Scripts

#### `build.bat` (Windows)
```batch
@echo off
:: Release build
msbuild scoreblacker.sln /p:Configuration=Release /p:Platform=AnyCPU

:: Output DLL
echo Build completed. Check bin\Release\ for DLL
pause
```

#### `clean_build.bat` (Windows)
```batch
@echo off
:: Clean existing build outputs
rmdir /s /q bin obj

:: Perform clean build
msbuild scoreblacker.sln /p:Configuration=Release /p:Platform=AnyCPU /t:Clean,Build

echo Clean build completed
pause
```

### Build Steps

1. **Build development version (Debug)**
   ```text
   Press F5 in Visual Studio (or Build > Build Solution)
   ```

2. **Build release version (Release)**
   ```text
   Switch Configuration to Release in Visual Studio
   Build > Build Solution
   ```

3. **Deploy**
   ```text
   Copy bin\Release\scoreblacker.dll to the MelonLoader Mods folder
   ```

## Code Structure and Conventions

### Naming Conventions

```csharp
// Classes: PascalCase
public class ScorePatches { }

// Methods: PascalCase
public static bool Prefix(...) { }

// Properties: PascalCase
public static float ScoreMultiplier { get; set; }

// Local variables, parameters: camelCase
float adjustedScore = originalScore * multiplier;

// Constants: UPPER_SNAKE_CASE
private const float SCORE_INCREMENT = 0.01f;

// Private fields: _camelCase (or camelCase)
private float _lastManipulatedScore = 0f;
```

### Code Style

#### Indentation
```csharp
// Use 4 spaces or tabs
public class Example
{
    public void Method()
    {
        if (condition)
        {
            DoSomething();
        }
    }
}
```

#### Comments
```csharp
// Single-line comment
/// <summary>
/// XML documentation for a method/class
/// </summary>
public void Method()
{
    // Code explanation
    int value = 0;
}
```

#### Method Length
- Recommended: 50 lines or fewer
- Split long methods into smaller methods
- Keep each method single-responsibility

## Harmony Patching Methodology

### Patch Types

#### 1. Prefix (before method execution)
```csharp
public static bool Prefix(ref int score)
{
    // Pre-processing before the method executes
    score = score * 2; // Double the score
    
    return true;  // true: run original method, false: skip original method
}
```

**Use cases**:
- Parameter preprocessing
- Conditional execution control
- Early return (`return false`)

#### 2. Postfix (after method execution)
```csharp
public static void Postfix(ref int __result)
{
    // Post-processing after the method executes
    __result = __result + 100; // Add 100 to return value
}
```

**Use cases**:
- Modifying return values
- Handling side effects
- Logging / monitoring

#### 3. Transpiler (modifying IL code — advanced)
```csharp
public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
{
    // Modify IL instructions (advanced technique)
    // Rarely used
}
```

### Patch Application Patterns

#### Pattern 1: Simple Prefix
```csharp
public static void Apply(Harmony harmony)
{
    var original = AccessTools.Method(typeof(TargetClass), "TargetMethod");
    var prefix = new HarmonyMethod(typeof(Patches), nameof(Prefix));
    
    harmony.Patch(original, prefix: prefix);
}

public static bool Prefix(TargetClass __instance, int value)
{
    MelonLogger.Msg($"TargetMethod called with value: {value}");
    return true;
}
```

#### Pattern 2: Combined Prefix + Postfix
```csharp
public static void Apply(Harmony harmony)
{
    var original = AccessTools.Method(typeof(TargetClass), "TargetMethod");
    var prefix = new HarmonyMethod(typeof(Patches), nameof(Prefix));
    var postfix = new HarmonyMethod(typeof(Patches), nameof(Postfix));
    
    harmony.Patch(original, prefix: prefix, postfix: postfix);
}

public static bool Prefix(TargetClass __instance)
{
    __instance.SomeField = GetModifiedValue();
    return true;
}

public static void Postfix(ref int __result)
{
    __result = ApplyModification(__result);
}
```

#### Pattern 3: Dynamic Method Discovery and Patching
```csharp
public static void Apply(Harmony harmony)
{
    var assembly = AppDomain.CurrentDomain.GetAssemblies()
        .FirstOrDefault(a => a.GetName().Name == "Assembly-CSharp");
    
    var type = assembly?.GetType("Game.ScoreSystem");
    var methods = type?.GetMethods()
        .Where(m => m.Name.Contains("Score"))
        .ToArray();
    
    foreach (var method in methods ?? new MethodInfo[0])
    {
        var prefix = new HarmonyMethod(typeof(Patches), nameof(GenericPrefix));
        harmony.Patch(method, prefix: prefix);
    }
}

public static bool GenericPrefix(MethodBase __originalMethod)
{
    MelonLogger.Msg($"Patched: {__originalMethod.Name}");
    return true;
}
```

## Debugging Techniques

### 1. Console Logging
```csharp
MelonLogger.Msg("Info message");
MelonLogger.Warning("Warning message");
MelonLogger.Error("Error message");
```

### 2. Breakpoints and Stepping
```text
Press F9 in Visual Studio to set a breakpoint
Press F10 to step over (line by line)
Press F11 to step into a function
```

### 3. Memory / Field Inspection
```csharp
// Inspect field value
var value = __instance.GetType()
    .GetField("_fieldName", AccessTools.all)
    ?.GetValue(__instance);
    
MelonLogger.Msg($"Field value: {value}");
```

### 4. Detailed Logging
```csharp
public static bool Prefix(TargetClass __instance, int param)
{
    if (DebugMode)
    {
        MelonLogger.Msg($"Method called");
        MelonLogger.Msg($"  Instance: {__instance}");
        MelonLogger.Msg($"  Param: {param}");
        MelonLogger.Msg($"  Field: {__instance.SomeField}");
    }
    return true;
}
```

## Testing Strategy

### Unit Testing
- Verify individual method behavior
- Test Prefix/Postfix logic

### Integration Testing
```text
In Local Mode:
1. Start the game
2. Play a chart
3. Check the score
4. Check judgments
5. Check UI updates
```

### Regression Testing
```text
After every version update:
1. Verify existing features still work properly
2. Check for performance degradation
3. Check whether any crashes occur
```

## Deployment and Releases

### Versioning
```text
MAJOR.MINOR.PATCH
1.2.3

- MAJOR: Major feature additions/changes
- MINOR: Small feature additions
- PATCH: Bug fixes
```

### Release Checklist
```text
☐ All features tested
☐ Bug fixes verified
☐ Version number updated
☐ CHANGELOG.md updated
☐ Release build performed
☐ DLL signed (optional)
☐ Distributed and announced
```

## Common Troubleshooting

### Patch Is Not Applied
```text
1. Verify method name (use exact name in AccessTools.Method)
2. Verify type name (full path including namespace)
3. Verify parameter signatures
4. Check console log for "Patching failed" messages
```

### `NullReferenceException`
```text
1. Check __instance: if (__instance == null) return;
2. Verify field initialization
3. Null-check reflection results
4. Use the null-conditional operator (?)
```

### Performance Degradation
```text
1. Simplify Prefix/Postfix logic
2. Remove unnecessary reflection
3. Lower logging verbosity
4. Cache resolved methods/fields
```

## Learning Resources

### Official Documentation
- [MelonLoader Documentation](https://melonwiki.xyz/)
- [Harmony Guide](https://harmony.pardeike.net/)
- [C# Official Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)

### Advanced Topics
- Understanding IL (Intermediate Language)
- Advanced reflection techniques
- Memory management and optimization
