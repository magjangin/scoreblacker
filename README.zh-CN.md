[한국어](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [简体中文](README.zh-CN.md)

> 本文是韩文 README 的翻译。

# ScoreBlacker

这是一个用于 Sixtar Gate: STARTRAIL 的 MelonLoader 模组，是分析并操控分数系统的工具。

## 概述

本模组使用 Harmony 补丁 Hook 游戏的分数计算系统，以受限的增量（每次 0.01）操控分数，并提供将所有判定强制改为 Perfect 的功能。

## 主要功能

### 1. 分数操控
- **受限的分数增长**：将原始分数增量限制为每次只增加 0.01
- **强制更改判定**：将所有判定（Great、Good、Miss 等）自动改为 Perfect
- **直接修改分数字段**：用操控后的值覆盖 JudgeScore、Score 属性及相关字段

### 2. 拦截结算记录
- **拦截最佳/本地保存**：拦截 `ManagerResult.ComparePlayResultHighScore`，防止更新最高分、全连和最高评级，以及调用 `SavePlayData`
- **拦截服务器排行榜提交**：拦截 `ManagerResult.PostRequestPlayResult`，防止调用 `LyrebirdServer.PostUserScore`
- **全局拦截策略**：当前版本没有条件开关，只要模组处于启用状态，就始终拦截结算保存和排行榜提交

### 3. 场景分析
- **游玩场景分析**：加载 "Play" 场景时自动查找并输出与 Score 相关的对象
- **类型分析**：在 Assembly-CSharp.dll 中自动查找与分数相关的类型、方法和字段
- **判定系统分析**：详细分析 RG_PS_Judgement 类型（字段、方法、判定类型 enum）

### 4. 键盘快捷键
- **按一次 ESC**：强制调用 `RG_PS_Pause.Show()` 和 `Start()` 方法
- **按两次 ESC**（0.5 秒内）：强制调用 `RG_PS_Pause.Close()` 方法
- **数字键 1**：强制调用 `Show()` 和 `Start()` 方法

### 5. 本地模式（Local Mode）
- **离线游玩**：无需联网即可运行游戏
- **测试环境**：可安全测试模组功能的隔离环境
- **调试模式**：详细记录所有变更，便于分析
- **开发便利性**：快速迭代测试和功能验证

详细信息请参阅[本地模式指南](판정조작모드-zh-CN/LOCAL_MODE.md)。

## 项目结构

### 核心类

#### `SceneDetector.cs`（主模组）
- MelonLoader 模组入口点
- 应用并管理 Harmony 补丁
- 处理键盘输入（ESC、数字键 1）
- 处理场景加载事件
- 管理分数操控设置（`ScoreMultiplier`、`AdditionalScore`、`DebugMode`）

#### `ScorePatches.cs`（分数补丁）
- `AddStarlightScore`：Hook 添加星光分数的方法
- `CalculateJudgeScore`：Hook 计算判定分数的方法
- `OnScoreUpdated`：Hook 更新分数的方法（核心逻辑）
  - 将判定强制改为 Perfect
  - 将分数限制为每次只增加 0.01
  - 直接修改 JudgeScore 字段
- Hook `Score` / `JudgeScore` 属性的 getter
- `AddCombo`：Hook 增加连击数的方法

#### `JudgePatches.cs`（判定补丁）
- `JudgeAction`：Hook 判定动作方法
  - 在 Postfix 中将所有判定改为 Perfect
  - 记录判定信息
- `JudgeDivergence`：Hook 判定分支方法
- `TryJudgeShortNote`：Hook 短音符判定方法

#### `WidgetPatches.cs`（UI 组件补丁）
- `PlayWidget.OnGetScore`：在 UI 显示分数时 Hook
- `RG_Scoreboard.InterpolateToScore`：Hook 计分板分数插值
- `HighscoreMeter.OnGetScore`：Hook 最高分计量条的分数
- 通用 Hook 方法：
  - `GenericIntPrefix`：Hook 带 1 个 int 参数的方法
  - `GenericFloatPrefix`：Hook 带 1 个 float 参数的方法
  - `GenericInt2Prefix`：Hook 带 2 个 int 参数的方法
  - `GenericFloat2Prefix`：Hook 带 2 个 float 参数的方法

#### `ResultPatches.cs`（拦截结算记录）
- `ManagerResult.ComparePlayResultHighScore`：拦截最佳分数、全连、最高评级的更新以及本地保存
- `ManagerResult.PostRequestPlayResult`：拦截服务器排行榜提交
- 拦截时的日志：
  - `[결과 차단] 베스트/로컬 저장 갱신을 차단했습니다.`（"[结算拦截] 已拦截最佳/本地保存的更新。"）
  - `[결과 차단] 서버 랭킹 제출을 차단했습니다.`（"[结算拦截] 已拦截服务器排行榜提交。"）

### 分析工具类

#### `SceneAnalyzer.cs`
- 在游玩场景中递归查找名称包含 "Score" 的对象
- 输出对象路径和组件信息
- 调用其他 Analyzer 进行详细分析

#### `JudgementAnalyzer.cs`
- 详细分析 `RG_PS_Judgement` 类型：
  - 输出所有字段
  - 详细分析与分数相关的方法
  - 详细分析与判定相关的方法
  - 分析 JudgeCounter 类型
  - 分析判定类型 enum（Perfect、Great、Good 等）

#### `ScoreTypeAnalyzer.cs`
- 查找名称包含 "Score" 的所有类型
- 查找与分数管理相关的类型（Manager、Judgement 等）
- 输出类型的方法、字段和属性

#### `PauseButtonsAnalyzer.cs`
- 分析 `RhythmGame.Play.PauseButtons` 类型
- 查找并分析与 Pause UI 相关的类型

## 工作原理

### 1. 初始化过程
1. 在 `SceneDetector.OnInitializeMelon()` 中应用 Harmony 补丁
2. 在 `ApplyScorePatches()` 中自动查找并 Hook 与分数相关的方法
3. 查找通用分数方法（`ApplyGenericScorePatches`）

### 2. 分数操控逻辑
1. **OnScoreUpdated Prefix**：
   - 将 JudgeCounter 的 judgeCount 数组中所有非 Perfect 的判定设为 0
   - 将所有判定加到 Perfect 索引（0）上
   - 从 JudgeScore 字段读取原始分数
   - 如果原始分数增加了 0.1 或以上，则将 `LastManipulatedScore` 增加 0.01
   - 用操控后的值替换参数 `__0`
   - 直接修改 JudgeScore 字段

2. **OnScoreUpdated Postfix**：
   - 检查 JudgeScore 字段是否恢复为原始值
   - 再次用操控后的值修改
   - 同时修改其他与 Score 相关的字段

3. **Hook 属性 getter**：
   - 读取 `Score` / `JudgeScore` 属性时返回操控后的值

### 3. 强制更改判定
- 在 `JudgeAction` Postfix 和 `OnScoreUpdated` Prefix 中：
  - 读取 JudgeCounter 的 `judgeCount` 数组
  - 将索引 1 及以上（非 Perfect 判定）的值全部设为 0
  - 将所有判定加到索引 0（Perfect）上

### 4. 通用方法 Hook
- 查找 Assembly-CSharp.dll 中的所有类型
- 自动 Hook 方法名包含 "Score" 或参数名包含 "score" 的方法
- 根据参数类型（int/float）选择合适的通用 Hook 方法

## 设置

### `SceneDetector` 静态字段
- `ScoreMultiplier`（float）：分数倍率（默认值：1.0f）
- `AdditionalScore`（float）：额外分数（默认值：0.0f）
- `DebugMode`（bool）：是否启用调试模式（默认值：false）
- `LastManipulatedScore`（float）：跟踪操控后的分数（每次增加 0.01）

## 构建

### 环境要求
- Visual Studio 2022（MSBuild）
- .NET Framework 4.7.2
- MelonLoader（需安装到游戏安装目录）
- Harmony（随 MelonLoader 提供）

### 构建方法
1. **普通构建**：运行 `build.bat`
2. **清理构建**：运行 `clean_build.bat`

构建输出：`scoreblacker\bin\Debug\scoreblacker.dll`

### 安装
1. 将构建好的 `scoreblacker.dll` 复制到游戏的 `Mods` 文件夹
2. 启动游戏时 MelonLoader 会自动加载

## 已 Hook 的方法列表

### RG_PS_Judgement 类
- `AddStarlightScore(float)`
- `CalculateJudgeScore(float)`（private）
- `OnScoreUpdated(int)`（private）
- `AddCombo(int)`（private）
- `JudgeAction()`
- `JudgeDivergence()`
- `TryJudgeShortNote()`
- `Score` 属性 getter
- `JudgeScore` 属性 getter

### UI 组件类
- `PlayWidget.OnGetScore(int)`
- `PlayWidget.OnGetScore(int, int)`
- `RG_Scoreboard.InterpolateToScore(int)`
- `HighscoreMeter.OnGetScore(int)`

### Result 类
- `ManagerResult.ComparePlayResultHighScore(PlayResult)`
- `ManagerResult.PostRequestPlayResult()`

### 通用 Hook
- 自动查找并 Hook Assembly-CSharp.dll 中所有与分数相关的方法

## 日志

### 调试模式（`DebugMode = true`）
- 记录所有已 Hook 方法的调用
- 分数变更记录
- 判定信息
- 字段修改记录

### 安静模式（`DebugMode = false`，默认）
- 只输出核心操作的日志
- 为防止刷屏而保持最少的日志

## 注意事项

1. **游戏版本兼容性**：游戏更新时，Assembly-CSharp.dll 的类型结构可能会发生变化
2. **记录拦截策略**：当前模组在启用期间始终拦截结算保存、最佳成绩更新和服务器排行榜提交
3. **调试模式**：启用后会输出大量日志，可能影响性能

## 许可

本项目出于教育和研究目的而制作。

## 扩展文档

有关本项目的更多详细信息，请参阅以下文档：

- **[本地模式指南](판정조작모드-zh-CN/LOCAL_MODE.md)**：本地模式的设置、使用方法、离线游玩方法
- **[架构指南](판정조작모드-zh-CN/ARCHITECTURE.md)**：项目结构、数据流、扩展点、性能考量
- **[开发指南](판정조작모드-zh-CN/DEVELOPMENT.md)**：开发环境配置、构建流程、Harmony 补丁方法论、调试技巧
- **[游戏代码推测](판정조작모드-zh-CN/GAME_CODE_ESTIMATION.md)**：游戏代码的逆向工程分析、类型结构、方法签名
