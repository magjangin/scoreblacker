[한국어](../판정조작모드/ARCHITECTURE.md) · [English](../판정조작모드-en/ARCHITECTURE.md) · [日本語](../판정조작모드-ja/ARCHITECTURE.md) · [简体中文](../판정조작모드-zh-CN/ARCHITECTURE.md)

> 本文档为韩语原版的翻译。

# ScoreBlacker 架构指南

## 项目架构概述

ScoreBlacker 采用基于 Harmony 补丁系统的模块化架构设计。

```text
┌─────────────────────────────────────────────┐
│         SceneDetector (Entry Point)         │
│  - 模组初始化与补丁管理                       │
│  - 输入处理与事件循环                         │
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

## 核心组件

### 1. `SceneDetector`（主模块）

**职责**：作为模组的入口点与协调器

```csharp
public class SceneDetector : MelonMod
{
    // 模组初始化
    public override void OnInitializeMelon();
    
    // 帧更新 (输入处理)
    public override void OnUpdate();
    
    // 场景加载事件处理
    private void OnSceneLoad(int buildIndex, string sceneName);
}
```

**责任**：
- 应用与管理 Harmony 补丁
- 处理键盘输入（ESC、`1` 键）
- 监听场景加载事件
- 管理全局配置

### 2. `ScorePatches`（分数修改模块）

**职责**：Hook 游戏的分数计算系统

```text
游戏分数系统
  ↓ [Prefix Hook]
ScorePatches.OnScoreUpdated()
  - 修改判定 (全部改为 Perfect)
  - 限制分数 (每次仅增加 0.01)
  - 修改 JudgeScore 字段
  ↓ [执行原方法]
  ↓ [Postfix Hook]
UI 更新
```

**主要方法**：
- `AddStarlightScore`：在添加星光分数时 Hook
- `CalculateJudgeScore`：在计算判定分数时 Hook
- `OnScoreUpdated`：在更新分数时 Hook（核心）
- 属性 getter Hook：`Score`、`JudgeScore`

### 3. `ResultPatches`（成绩记录拦截模块）

**职责**：在结算界面拦截本地记录更新和服务器排行榜提交

```text
ManagerResult.ComparePlayResultHighScore()
  ↓ [Prefix Hook]
ResultPatches.BlockComparePlayResultHighScore()
  - 拦截 highScore/fullCombo/rank 更新
  - 拦截 SavePlayData 调用
  ↓ [不执行原方法]

ManagerResult.PostRequestPlayResult()
  ↓ [Prefix Hook]
ResultPatches.BlockPostRequestPlayResult()
  - 拦截 LyrebirdServer.PostUserScore 调用
  ↓ [不执行原方法]
```

当前策略不设条件门控，只要模组处于启用状态，始终拦截成绩保存、最佳成绩更新与服务器排行榜提交。

### 4. `JudgePatches`（判定修改模块）

**职责**：Hook 游戏的判定系统，将所有判定改为 Perfect

```text
玩家音符输入
  ↓
游戏判定系统 (决定 Great、Good、Miss 等)
  ↓ [Postfix Hook]
JudgePatches.JudgeAction()
  - 强制将判定修改为 Perfect
  - 记录判定日志
  ↓
向游戏分数系统传递 Perfect 判定
```

**主要方法**：
- `JudgeAction`：执行判定时 Hook
- `JudgeDivergence`：Hook 判定分支处理
- `TryJudgeShortNote`：Hook 短音符判定

### 5. 分析工具类

用于分析和理解游戏结构的工具：

#### `SceneAnalyzer`
- 搜索名称包含 `"Score"` 的对象
- 映射对象层级结构
- 提取组件信息

#### `JudgementAnalyzer`
- 详细分析 `RG_PS_Judgement` 类型
- 提取字段、方法与枚举信息
- 分析判定计数器结构

#### `ScoreTypeAnalyzer`
- 搜索所有与分数相关的类型
- 分析类型继承层级
- 分析方法/字段签名

## 数据流

### 分数修改流程

```text
1. 游戏中发生音符判定
        ↓
2. JudgePatches.JudgeAction() [Postfix]
   → 将判定修改为 Perfect
   → 记录判定信息
        ↓
3. 运行游戏分数系统
   (基于修改后的判定计算分数)
        ↓
4. ScorePatches.OnScoreUpdated() [Prefix]
   → 操作 JudgeCounter 数组
     (将非 Perfect 归零，全部累加到 Perfect)
   → 从原始分数读取 JudgeScore
   → 限制分数增量 (每次仅 0.01)
   → 更新 LastManipulatedScore
        ↓
5. 执行原方法
   (使用修改后的数据更新 UI)
```

### 成绩记录拦截流程

```text
1. 结算界面 ManagerResult.Start() 运行
        ↓
2. 调用 ComparePlayResultHighScore(playResult)
        ↓
3. ResultPatches.BlockComparePlayResultHighScore() [Prefix]
   → 拦截最佳/本地保存更新
        ↓
4. 调用 PostRequestPlayResult()
        ↓
5. ResultPatches.BlockPostRequestPlayResult() [Prefix]
   → 拦截服务器排行榜提交
```

## 扩展点（Extension Points）

### 添加新补丁

```csharp
// 1. 创建新补丁类
public class NewPatches
{
    public static void Apply(Harmony harmony)
    {
        // 定义 Harmony 补丁
        var method = AccessTools.Method(typeof(TargetClass), "TargetMethod");
        var prefix = new HarmonyMethod(typeof(NewPatches), nameof(Prefix));
        harmony.Patch(method, prefix: prefix);
    }
    
    public static bool Prefix(/* parameters */)
    {
        // 处理逻辑
        return true; // 执行原方法
    }
}

// 2. 在 SceneDetector 中调用
private void ApplyPatches(Harmony harmony)
{
    NewPatches.Apply(harmony);
}
```

### 添加新分析工具

```csharp
public class NewAnalyzer
{
    public static void Analyze()
    {
        // 分析逻辑
        MelonLogger.Msg("Analysis Result...");
    }
}

// 在 OnUpdate 中按下特定按键时调用
if (Input.GetKeyDown(KeyCode.F9))
{
    NewAnalyzer.Analyze();
}
```

## 补丁应用顺序

1. **应用 `ScorePatches`**（分数修改）
2. **应用 `ResultPatches`**（成绩保存/排行榜拦截）
3. **应用 `JudgePatches`**（判定修改）
4. **应用其他补丁**（UI、组件等）

该顺序非常重要。必须先修改判定，分数计算才能正常工作。

## 性能考量

### 已优化部分
- 仅在初始化时执行方法搜索（Hook 阶段从 `O(n) → O(1)`）
- Prefix/Postfix 仅执行最精简的逻辑
- 操作数组时采用直接访问

### 性能影响
- Harmony 补丁：每次 Hook 调用约 1–2ms（可忽略）
- 分析工具：仅在初始加载时运行
- 调试日志：开启时会产生轻微开销

## 调试指南

### 问题排查步骤

1. **启用 `DebugMode`**
   ```csharp
   public static bool DebugMode = true;
   ```

2. **检查控制台日志**
   - 补丁是否成功应用
   - 方法 Hook 是否成功
   - 各步骤的处理结果

3. **运行分析工具**
   ```text
   - ESC: 游戏状态快照
   - F1: Scene 分析
   - F2: Judge 系统分析
   ```

4. **代码追踪**
   - `OnScoreUpdated` 是否执行
   - `JudgeCounter` 数组状态
   - 分数值变化

## 安全性与稳定性

### 安全内存访问
- 使用反射时进行 null 检查
- 使用 `try-catch` 进行异常处理
- 防止非法偏移量访问

### 游戏稳定性
- 避免在 Prefix 中过度修改游戏状态
- 保持原方法正常执行（除明确拦截的方法外）
- 发生异常时记录日志并继续运行

## 迁移指南

### 游戏版本更新时

1. **检查方法签名**
   - 确认目标方法是否仍然存在
   - 检查参数是否发生变化

2. **运行分析工具**
   ```text
   F2: 分析新的方法结构
   ```

3. **更新补丁**
   - 修复发生变更的方法补丁
   - 按需添加新方法

4. **测试**
   ```text
   在本地模式下测试功能
   ```
