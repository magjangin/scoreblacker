[한국어](../판정조작모드/DEVELOPMENT.md) · [English](../판정조작모드-en/DEVELOPMENT.md) · [日本語](../판정조작모드-ja/DEVELOPMENT.md) · [简体中文](../판정조작모드-zh-CN/DEVELOPMENT.md)

> 本文档为韩语原版的翻译。

# ScoreBlacker 开发指南

## 开发环境配置

### 必备条件

1. **Visual Studio 2019 及以上**
   - 支持 C# 7.3 及以上
   - .NET Framework 4.7.2

2. **MelonLoader**
   - ScoreBlacker 的基础平台
   - 提供游戏模组加载及 Harmony 补丁支持
   - [MelonLoader 官方网站](https://melonwiki.xyz/)

3. **Harmony 库**
   - 随 MelonLoader 附带
   - 支持 IL 级别的方法补丁

4. **Sixtar Gate STARTRAIL**
   - 目标游戏
   - 需更新至最新版本

### 开发环境搭建步骤

```text
1. 克隆/下载项目
2. 打开 scoreblacker.sln (Visual Studio)
3. 还原依赖包
4. 设置构建配置 (Debug/Release)
5. 编译并生成 DLL
6. 部署到 MelonLoader Mods 文件夹
7. 启动游戏并测试
```

## 构建流程

### 构建脚本

#### `build.bat` (Windows)
```batch
@echo off
:: Release 构建
msbuild scoreblacker.sln /p:Configuration=Release /p:Platform=AnyCPU

:: 输出 DLL
echo Build completed. Check bin\Release\ for DLL
pause
```

#### `clean_build.bat` (Windows)
```batch
@echo off
:: 清理已有构建产物
rmdir /s /q bin obj

:: 执行清理构建
msbuild scoreblacker.sln /p:Configuration=Release /p:Platform=AnyCPU /t:Clean,Build

echo Clean build completed
pause
```

### 构建步骤

1. **构建开发版本 (Debug)**
   ```text
   在 Visual Studio 中按 F5（或 Build > Build Solution）
   ```

2. **构建发布版本 (Release)**
   ```text
   在 Visual Studio 中将 Configuration 切换为 Release
   Build > Build Solution
   ```

3. **部署**
   ```text
   将 bin\Release\scoreblacker.dll 复制到 MelonLoader Mods 文件夹
   ```

## 代码结构与编写规范

### 命名规范

```csharp
// 类: PascalCase
public class ScorePatches { }

// 方法: PascalCase
public static bool Prefix(...) { }

// 属性: PascalCase
public static float ScoreMultiplier { get; set; }

// 局部变量、参数: camelCase
float adjustedScore = originalScore * multiplier;

// 常量: UPPER_SNAKE_CASE
private const float SCORE_INCREMENT = 0.01f;

// 私有字段: _camelCase (或 camelCase)
private float _lastManipulatedScore = 0f;
```

### 代码风格

#### 缩进
```csharp
// 使用 4 个空格或 Tab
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

#### 注释编写
```csharp
// 单行注释
/// <summary>
/// 方法/类的 XML 文档注释
/// </summary>
public void Method()
{
    // 代码说明
    int value = 0;
}
```

#### 方法长度
- 建议：50 行以内
- 将过长的方法拆分为多个方法
- 保持每个方法单一职责

## Harmony 补丁方法论

### 补丁类型

#### 1. Prefix（方法执行前）
```csharp
public static bool Prefix(ref int score)
{
    // 方法执行前的预处理
    score = score * 2; // 分数翻倍
    
    return true;  // true: 执行原方法, false: 跳过原方法
}
```

**应用场景**：
- 参数预处理
- 条件执行控制
- 提前返回 (`return false`)

#### 2. Postfix（方法执行后）
```csharp
public static void Postfix(ref int __result)
{
    // 方法执行后的后处理
    __result = __result + 100; // 在返回值上加 100
}
```

**应用场景**：
- 修改返回值
- 处理副作用
- 日志记录 / 监控

#### 3. Transpiler（修改 IL 代码 — 高级）
```csharp
public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
{
    // 修改 IL 代码（高级技巧）
    // 较少使用
}
```

### 补丁应用模式

#### 模式 1：简单 Prefix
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

#### 模式 2：组合 Prefix + Postfix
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

#### 模式 3：动态方法搜索与补丁应用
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

## 调试技巧

### 1. 控制台日志
```csharp
MelonLogger.Msg("信息日志");
MelonLogger.Warning("警告日志");
MelonLogger.Error("错误日志");
```

### 2. 断点与单步调试
```text
在 Visual Studio 中按 F9 设置断点
按 F10 单步跳过（逐行执行）
按 F11 单步进入函数内部
```

### 3. 内存字段检查
```csharp
// 查看字段值
var value = __instance.GetType()
    .GetField("_fieldName", AccessTools.all)
    ?.GetValue(__instance);
    
MelonLogger.Msg($"Field value: {value}");
```

### 4. 详细日志输出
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

## 测试策略

### 单元测试
- 验证单个方法的行为
- 测试 Prefix/Postfix 逻辑

### 集成测试
```text
在本地模式下：
1. 启动游戏
2. 游玩曲目
3. 检查分数
4. 检查判定
5. 检查 UI 更新
```

### 回归测试
```text
每次版本更新后：
1. 确认现有功能是否正常运行
2. 检查是否存在性能下降
3. 检查是否发生崩溃
```

## 部署与发布

### 版本控制
```text
MAJOR.MINOR.PATCH
1.2.3

- MAJOR: 重大功能新增/变更
- MINOR: 小型功能新增
- PATCH: 缺陷修复
```

### 发布检查清单
```text
☐ 完成全部功能测试
☐ 确认缺陷已修复
☐ 更新版本号
☐ 编写 CHANGELOG.md
☐ 执行 Release 构建
☐ 为 DLL 文件签名（可选）
☐ 发布并公告
```

## 常见问题排查

### 补丁未生效
```text
1. 检查方法名（在 AccessTools.Method 中使用准确名称）
2. 检查类型名（包含命名空间的完整路径）
3. 检查参数签名
4. 在控制台日志中查看 "Patching failed" 消息
```

### `NullReferenceException`
```text
1. 检查 __instance：if (__instance == null) return;
2. 检查字段初始化状态
3. 对反射结果进行 null 检查
4. 使用空条件运算符 (?)
```

### 性能下降
```text
1. 简化 Prefix/Postfix 逻辑
2. 移除不必要的反射调用
3. 降低日志输出级别
4. 使用方法缓存
```

## 学习资料

### 官方文档
- [MelonLoader 文档](https://melonwiki.xyz/)
- [Harmony 指南](https://harmony.pardeike.net/)
- [C# 官方文档](https://docs.microsoft.com/zh-cn/dotnet/csharp/)

### 进阶主题
- 理解 IL (Intermediate Language)
- 高级反射技巧
- 内存管理与优化
