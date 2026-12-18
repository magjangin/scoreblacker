[한국어](../판정조작모드/GAME_CODE_ESTIMATION.md) · [English](../판정조작모드-en/GAME_CODE_ESTIMATION.md) · [日本語](../판정조작모드-ja/GAME_CODE_ESTIMATION.md) · [简体中文](../판정조작모드-zh-CN/GAME_CODE_ESTIMATION.md)

> 本文档为韩语原版的翻译。

# Sixtar Gate STARTRAIL 游戏代码推测文档

本文档是基于 ScoreBlacker 模组的逆向工程分析所推测的游戏代码结构说明。

## 目录

1. [核心类型结构](#核心类型结构)
2. [判定系统](#判定系统)
3. [分数系统](#分数系统)
4. [UI 系统](#ui-系统)
5. [方法签名](#方法签名)
6. [数据结构](#数据结构)

---

## 核心类型结构

### 1. `RhythmGame.Play.RG_PS_Judgement`

负责游戏判定与分数计算的核心类。

#### 推测类结构

```csharp
namespace RhythmGame.Play
{
    public class RG_PS_Judgement
    {
        // 判定计数器 (Perfect, Great, Good, Miss 等)
        private JudgeCounter JudgeCount { get; set; }
        
        // 判定分数 (float)
        private float JudgeScore { get; set; }
        
        // 最终分数 (int, 显示在 UI 上的值)
        public int Score { get; }
        
        // 星光分数
        private float StarlightScore { get; set; }
        
        // 当前连击
        private int Combo { get; set; }
        
        // 分数增加方法
        public void AddStarlightScore(float score);
        
        // 判定分数计算 (private)
        private void CalculateJudgeScore(float delta);
        
        // 分数更新回调 (private)
        private void OnScoreUpdated(int score);
        
        // 执行判定动作
        public void JudgeAction();
        
        // 判定分支处理
        public void JudgeDivergence();
        
        // 尝试判定短音符
        public void TryJudgeShortNote();
        
        // 增加连击 (private)
        private void AddCombo(int delta);
    }
}
```

#### 主要职责

- **判定处理**：在判定音符时决定 Perfect、Great、Good、Miss 等判定类型
- **分数计算**：根据判定计算并累计分数
- **连击管理**：根据连续判定增加或重置连击
- **分数更新**：分数发生变化时通知 UI

---

### 2. `JudgeCounter`

存储各类判定计数的数据结构。

#### 推测结构

```csharp
public class JudgeCounter
{
    // 按判定分类的计数数组
    // 索引 0: Perfect
    // 索引 1: Great
    // 索引 2: Good
    // 索引 3: Miss
    // 索引 4: Fast (过早判定)
    // 索引 5: Slow (过晚判定)
    private int[] judgeCount;
    
    // 也可能由独立属性构成:
    // public int Perfect { get; set; }
    // public int Great { get; set; }
    // public int Good { get; set; }
    // public int Miss { get; set; }
    // public int Fast { get; set; }
    // public int Slow { get; set; }
}
```

---

## 判定系统

### 判定类型枚举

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

### 判定处理流程

1. **检测到音符输入** → 调用 `TryJudgeShortNote()` 或类似方法
2. **判定计算** → 调用 `JudgeAction()` 或 `JudgeDivergence()`
3. **分数计算** → 调用 `CalculateJudgeScore()`
4. **分数更新** → 调用 `OnScoreUpdated()`
5. **UI 更新** → 调用各 UI 组件的 `OnGetScore()`

---

## 分数系统

### 分数计算方式

#### 1. 判定分数计算 (`CalculateJudgeScore`)

```csharp
private void CalculateJudgeScore(float delta)
{
    // delta: 本次判定新增的分数
    // 将 delta 加到 JudgeScore 上
    JudgeScore += delta;
    
    // 可根据判定类型应用不同的分数倍率
    // Perfect: 1.0x
    // Great: 0.8x
    // Good: 0.6x
    // Miss: 0x
}
```

#### 2. 星光分数增加 (`AddStarlightScore`)

```csharp
public void AddStarlightScore(float score)
{
    // 增加星光分数
    StarlightScore += score;
    
    // 也可能计入最终分数
    // Score = (int)(JudgeScore + StarlightScore);
}
```

#### 3. 分数更新 (`OnScoreUpdated`)

```csharp
private void OnScoreUpdated(int score)
{
    // score: 新的最终分数
    Score = score;
    
    // 向 UI 组件通知分数变化
    // 调用 PlayWidget.OnGetScore(score)
    // 调用 RG_Scoreboard.InterpolateToScore(score)
    // 调用 HighscoreMeter.OnGetScore(score)
}
```

### 分数字段关系

```text
JudgeScore (float) ──┐
                     ├──> Score (int) ──> UI 显示
StarlightScore (float) ┘
```

- `JudgeScore`：由判定产生的基础分数（`float`）
- `StarlightScore`：额外奖励分数（`float`）
- `Score`：最终分数（`int`，显示于 UI）

---

## UI 系统

### 1. `RhythmGame.Play.PlayWidget`

在游戏游玩过程中显示分数的 UI 组件。

#### 推测结构

```csharp
namespace RhythmGame.Play
{
    public class PlayWidget : MonoBehaviour
    {
        // 分数更新回调 (单参数)
        public void OnGetScore(int score)
        {
            // 在 UI 中显示分数
            // 例: scoreText.text = score.ToString();
        }
        
        // 分数更新回调 (分数 + 目标分数)
        public void OnGetScore(int score, int targetScore)
        {
            // 在 UI 中显示分数及目标分数
            // 例: scoreText.text = $"{score} / {targetScore}";
        }
    }
}
```

### 2. `RG_Scoreboard`

记分板 UI 组件。

#### 推测结构

```csharp
public class RG_Scoreboard : MonoBehaviour
{
    // 平滑插值显示分数
    public void InterpolateToScore(int targetScore)
    {
        // 从当前显示分数平滑过渡到 targetScore
        // 使用协程或 DOTween 等方式制作动画
    }
}
```

### 3. `RhythmGame.Play.HighscoreMeter`

最高分仪表盘 UI 组件。

#### 推测结构

```csharp
namespace RhythmGame.Play
{
    public class HighscoreMeter : MonoBehaviour
    {
        // 更新最高分
        public void OnGetScore(int score)
        {
            // 更新最高分进度条
            // 例: meter.fillAmount = (float)score / maxScore;
        }
    }
}
```

### 4. `RhythmGame.Play.RG_PS_Pause`

管理暂停 UI 的类。

#### 推测结构

```csharp
namespace RhythmGame.Play
{
    public class RG_PS_Pause : MonoBehaviour
    {
        // 显示暂停 UI
        public void Show(int curScore, float startFinishRatio)
        {
            // curScore: 当前分数
            // startFinishRatio: 起止进度比例 (0.0 ~ 1.0)
            // 激活暂停菜单 UI
        }
        
        // 启动暂停 UI (动画等)
        public void Start()
        {
            // 启动暂停动画
        }
        
        // 关闭暂停 UI
        public void Close()
        {
            // 停用暂停菜单 UI
            // 恢复游戏
        }
    }
}
```

---

## 方法签名

### `RG_PS_Judgement` 类

| 方法 | 访问权限 | 返回类型 | 参数 | 说明 |
|------|----------|----------|------|------|
| `AddStarlightScore` | public | void | `float score` | 增加星光分数 |
| `CalculateJudgeScore` | private | void | `float delta` | 计算判定分数 |
| `OnScoreUpdated` | private | void | `int score` | 分数更新回调 |
| `JudgeAction` | public | void | - | 执行判定动作 |
| `JudgeDivergence` | public | void | - | 处理判定分支 |
| `TryJudgeShortNote` | public | void | - | 尝试判定短音符 |
| `AddCombo` | private | void | `int delta` | 增加连击 |

### UI 组件类

| 类 | 方法 | 访问权限 | 返回类型 | 参数 | 说明 |
|----|------|----------|----------|------|------|
| `PlayWidget` | `OnGetScore` | public | void | `int score` | 分数更新（单参数） |
| `PlayWidget` | `OnGetScore` | public | void | `int score, int targetScore` | 分数更新（双参数） |
| `RG_Scoreboard` | `InterpolateToScore` | public | void | `int score` | 分数插值动画 |
| `HighscoreMeter` | `OnGetScore` | public | void | `int score` | 最高分更新 |
| `RG_PS_Pause` | `Show` | public | void | `int curScore, float startFinishRatio` | 显示暂停 UI |
| `RG_PS_Pause` | `Start` | public | void | - | 启动暂停 UI |
| `RG_PS_Pause` | `Close` | public | void | - | 关闭暂停 UI |

---

## 数据结构

### `JudgeCounter` 结构

```csharp
public class JudgeCounter
{
    // 按判定分类的计数数组
    // 索引映射:
    // [0] = Perfect
    // [1] = Great
    // [2] = Good
    // [3] = Miss
    // [4] = Fast
    // [5] = Slow
    private int[] judgeCount;
    
    // 或以属性形式:
    // public int Perfect { get; set; }
    // public int Great { get; set; }
    // public int Good { get; set; }
    // public int Miss { get; set; }
    // public int Fast { get; set; }
    // public int Slow { get; set; }
}
```

### `RG_PS_Judgement` 字段/属性

| 名称 | 类型 | 访问权限 | 说明 |
|------|------|----------|------|
| `JudgeCount` | `JudgeCounter` | private | 判定计数器 |
| `JudgeScore` | `float` | private | 判定分数 |
| `Score` | `int` | public (仅 getter) | 最终分数 |
| `StarlightScore` | `float` | private | 星光分数 |
| `Combo` | `int` | private | 当前连击 |

---

## 分数计算流程图

```text
音符输入
    ↓
TryJudgeShortNote() / JudgeAction()
    ↓
确定判定类型 (Perfect/Great/Good/Miss)
    ↓
更新 JudgeCounter (judgeCount[type]++)
    ↓
调用 CalculateJudgeScore(delta)
    ↓
JudgeScore += delta
    ↓
调用 OnScoreUpdated(Score)
    ↓
Score = (int)JudgeScore (或 Score = (int)(JudgeScore + StarlightScore))
    ↓
UI 更新:
  - PlayWidget.OnGetScore(Score)
  - RG_Scoreboard.InterpolateToScore(Score)
  - HighscoreMeter.OnGetScore(Score)
```

---

## 推测依据

本文档的推测基于以下依据编写：

1. **反射分析**：通过 `JudgementAnalyzer`、`ScoreTypeAnalyzer` 分析 `Assembly-CSharp.dll` 的类型结构
2. **方法 Hook**：通过 Harmony 补丁确认实际被调用的方法签名
3. **字段访问**：通过反射读写字段来推测数据结构
4. **日志分析**：通过调试模式下输出的日志把握运行流程

---

## 注意事项

- 本文档内容为**推测**，可能与实际游戏代码存在差异。
- 游戏更新时代码结构可能会发生变化。
- 部分方法或字段可能为 `private`，因此难以确认其精确结构。
- 实际实现中可能会使用 Unity 协程、事件系统等机制。

---

## 参考资料

- ScoreBlacker 模组源代码
- MelonLoader 日志输出
- Harmony 补丁分析结果
