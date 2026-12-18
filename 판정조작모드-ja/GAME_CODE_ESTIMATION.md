[한국어](../판정조작모드/GAME_CODE_ESTIMATION.md) · [English](../판정조작모드-en/GAME_CODE_ESTIMATION.md) · [日本語](../판정조작모드-ja/GAME_CODE_ESTIMATION.md) · [简体中文](../판정조작모드-zh-CN/GAME_CODE_ESTIMATION.md)

> このドキュメントは韓国語版の翻訳です。

# Sixtar Gate STARTRAIL ゲームコード推定ドキュメント

このドキュメントは、ScoreBlacker MOD のリバースエンジニアリング解析に基づいて推定したゲームコード構造をまとめたものです。

## 目次

1. [コア型構造](#コア型構造)
2. [判定システム](#判定システム)
3. [スコアシステム](#スコアシステム)
4. [UI システム](#ui-システム)
5. [メソッドシグネチャ](#メソッドシグネチャ)
6. [データ構造](#データ構造)

---

## コア型構造

### 1. `RhythmGame.Play.RG_PS_Judgement`

ゲームの判定およびスコア計算を担当するコアクラスです。

#### 推定クラス構造

```csharp
namespace RhythmGame.Play
{
    public class RG_PS_Judgement
    {
        // 判定カウンター (Perfect, Great, Good, Miss など)
        private JudgeCounter JudgeCount { get; set; }
        
        // 判定スコア (float)
        private float JudgeScore { get; set; }
        
        // 最終スコア (int, UI に表示される値)
        public int Score { get; }
        
        // スターライトスコア
        private float StarlightScore { get; set; }
        
        // 現在のコンボ
        private int Combo { get; set; }
        
        // スコア加算メソッド
        public void AddStarlightScore(float score);
        
        // 判定スコア計算 (private)
        private void CalculateJudgeScore(float delta);
        
        // スコア更新コールバック (private)
        private void OnScoreUpdated(int score);
        
        // 判定アクション実行
        public void JudgeAction();
        
        // 判定分岐処理
        public void JudgeDivergence();
        
        // ショートノーツ判定の試行
        public void TryJudgeShortNote();
        
        // コンボ加算 (private)
        private void AddCombo(int delta);
    }
}
```

#### 主な役割

- **判定処理**: ノーツ判定時に Perfect、Great、Good、Miss などの判定タイプを決定
- **スコア計算**: 判定に応じたスコア計算と累積
- **コンボ管理**: 連続判定に応じたコンボの増加／リセット
- **スコア更新**: スコア変更時に UI へ通知

---

### 2. `JudgeCounter`

判定別のカウントを保存するデータ構造です。

#### 推定構造

```csharp
public class JudgeCounter
{
    // 判定別カウント配列
    // インデックス 0: Perfect
    // インデックス 1: Great
    // インデックス 2: Good
    // インデックス 3: Miss
    // インデックス 4: Fast (早い判定)
    // インデックス 5: Slow (遅い判定)
    private int[] judgeCount;
    
    // または個別のプロパティで構成されている可能性あり:
    // public int Perfect { get; set; }
    // public int Great { get; set; }
    // public int Good { get; set; }
    // public int Miss { get; set; }
    // public int Fast { get; set; }
    // public int Slow { get; set; }
}
```

---

## 判定システム

### 判定タイプ Enum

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

### 判定処理フロー

1. **ノーツ入力を検出** → `TryJudgeShortNote()` または類似メソッドを呼び出し
2. **判定計算** → `JudgeAction()` または `JudgeDivergence()` を呼び出し
3. **スコア計算** → `CalculateJudgeScore()` を呼び出し
4. **スコア更新** → `OnScoreUpdated()` を呼び出し
5. **UI 更新** → 各 UI ウィジェットの `OnGetScore()` を呼び出し

---

## スコアシステム

### スコア計算方式

#### 1. 判定スコア計算 (`CalculateJudgeScore`)

```csharp
private void CalculateJudgeScore(float delta)
{
    // delta: 今回の判定で加算されるスコア
    // JudgeScore に delta を加算
    JudgeScore += delta;
    
    // 判定タイプに応じて異なるスコア倍率を適用可能
    // Perfect: 1.0x
    // Great: 0.8x
    // Good: 0.6x
    // Miss: 0x
}
```

#### 2. スターライトスコア加算 (`AddStarlightScore`)

```csharp
public void AddStarlightScore(float score)
{
    // スターライトスコアを加算
    StarlightScore += score;
    
    // 最終スコアに反映される可能性あり
    // Score = (int)(JudgeScore + StarlightScore);
}
```

#### 3. スコア更新 (`OnScoreUpdated`)

```csharp
private void OnScoreUpdated(int score)
{
    // score: 新しい最終スコア
    Score = score;
    
    // UI ウィジェットへスコア変更を通知
    // PlayWidget.OnGetScore(score) 呼び出し
    // RG_Scoreboard.InterpolateToScore(score) 呼び出し
    // HighscoreMeter.OnGetScore(score) 呼び出し
}
```

### スコアフィールドの関係

```text
JudgeScore (float) ──┐
                     ├──> Score (int) ──> UI 表示
StarlightScore (float) ┘
```

- `JudgeScore`: 判定に応じた基本スコア（`float`）
- `StarlightScore`: 追加ボーナススコア（`float`）
- `Score`: 最終スコア（`int`、UI に表示）

---

## UI システム

### 1. `RhythmGame.Play.PlayWidget`

ゲームプレイ中にスコアを表示する UI ウィジェットです。

#### 推定構造

```csharp
namespace RhythmGame.Play
{
    public class PlayWidget : MonoBehaviour
    {
        // スコア更新コールバック (単一パラメータ)
        public void OnGetScore(int score)
        {
            // UI にスコアを表示
            // 例: scoreText.text = score.ToString();
        }
        
        // スコア更新コールバック (スコア + 目標スコア)
        public void OnGetScore(int score, int targetScore)
        {
            // UI にスコアおよび目標スコアを表示
            // 例: scoreText.text = $"{score} / {targetScore}";
        }
    }
}
```

### 2. `RG_Scoreboard`

スコアボード UI コンポーネントです。

#### 推定構造

```csharp
public class RG_Scoreboard : MonoBehaviour
{
    // スコアを滑らかに補間して表示
    public void InterpolateToScore(int targetScore)
    {
        // 現在表示中のスコアから targetScore へ滑らかに遷移
        // コルーチンまたは DOTween 等を使用してアニメーション
    }
}
```

### 3. `RhythmGame.Play.HighscoreMeter`

ハイスコアメーター UI コンポーネントです。

#### 推定構造

```csharp
namespace RhythmGame.Play
{
    public class HighscoreMeter : MonoBehaviour
    {
        // ハイスコア更新
        public void OnGetScore(int score)
        {
            // ハイスコアメーターバーを更新
            // 例: meter.fillAmount = (float)score / maxScore;
        }
    }
}
```

### 4. `RhythmGame.Play.RG_PS_Pause`

一時停止 UI を管理するクラスです。

#### 推定構造

```csharp
namespace RhythmGame.Play
{
    public class RG_PS_Pause : MonoBehaviour
    {
        // 一時停止 UI 表示
        public void Show(int curScore, float startFinishRatio)
        {
            // curScore: 現在のスコア
            // startFinishRatio: 開始/終了の進行比率 (0.0 ~ 1.0)
            // 一時停止メニュー UI を有効化
        }
        
        // 一時停止 UI 開始 (アニメーション等)
        public void Start()
        {
            // 一時停止アニメーションを開始
        }
        
        // 一時停止 UI を閉じる
        public void Close()
        {
            // 一時停止メニュー UI を無効化
            // ゲームを再開
        }
    }
}
```

---

## メソッドシグネチャ

### `RG_PS_Judgement` クラス

| メソッド | アクセス修飾子 | 戻り値型 | パラメータ | 説明 |
|----------|----------------|----------|------------|------|
| `AddStarlightScore` | public | void | `float score` | スターライトスコア加算 |
| `CalculateJudgeScore` | private | void | `float delta` | 判定スコア計算 |
| `OnScoreUpdated` | private | void | `int score` | スコア更新コールバック |
| `JudgeAction` | public | void | - | 判定アクション実行 |
| `JudgeDivergence` | public | void | - | 判定分岐処理 |
| `TryJudgeShortNote` | public | void | - | ショートノーツ判定試行 |
| `AddCombo` | private | void | `int delta` | コンボ加算 |

### UI ウィジェットクラス

| クラス | メソッド | アクセス修飾子 | 戻り値型 | パラメータ | 説明 |
|--------|----------|----------------|----------|------------|------|
| `PlayWidget` | `OnGetScore` | public | void | `int score` | スコア更新（単一） |
| `PlayWidget` | `OnGetScore` | public | void | `int score, int targetScore` | スコア更新（二重） |
| `RG_Scoreboard` | `InterpolateToScore` | public | void | `int score` | スコア補間アニメーション |
| `HighscoreMeter` | `OnGetScore` | public | void | `int score` | ハイスコア更新 |
| `RG_PS_Pause` | `Show` | public | void | `int curScore, float startFinishRatio` | 一時停止 UI 表示 |
| `RG_PS_Pause` | `Start` | public | void | - | 一時停止 UI 開始 |
| `RG_PS_Pause` | `Close` | public | void | - | 一時停止 UI 閉じる |

---

## データ構造

### `JudgeCounter` 構造

```csharp
public class JudgeCounter
{
    // 判定別カウント配列
    // インデックスマッピング:
    // [0] = Perfect
    // [1] = Great
    // [2] = Good
    // [3] = Miss
    // [4] = Fast
    // [5] = Slow
    private int[] judgeCount;
    
    // またはプロパティとして:
    // public int Perfect { get; set; }
    // public int Great { get; set; }
    // public int Good { get; set; }
    // public int Miss { get; set; }
    // public int Fast { get; set; }
    // public int Slow { get; set; }
}
```

### `RG_PS_Judgement` フィールド／プロパティ

| 名前 | 型 | アクセス修飾子 | 説明 |
|------|----|----------------|------|
| `JudgeCount` | `JudgeCounter` | private | 判定カウンター |
| `JudgeScore` | `float` | private | 判定スコア |
| `Score` | `int` | public (getter only) | 最終スコア |
| `StarlightScore` | `float` | private | スターライトスコア |
| `Combo` | `int` | private | 現在のコンボ |

---

## スコア計算フロー図

```text
ノーツ入力
    ↓
TryJudgeShortNote() / JudgeAction()
    ↓
判定タイプ決定 (Perfect/Great/Good/Miss)
    ↓
JudgeCounter 更新 (judgeCount[type]++)
    ↓
CalculateJudgeScore(delta) 呼び出し
    ↓
JudgeScore += delta
    ↓
OnScoreUpdated(Score) 呼び出し
    ↓
Score = (int)JudgeScore (または Score = (int)(JudgeScore + StarlightScore))
    ↓
UI 更新:
  - PlayWidget.OnGetScore(Score)
  - RG_Scoreboard.InterpolateToScore(Score)
  - HighscoreMeter.OnGetScore(Score)
```

---

## 推定の根拠

このドキュメントの推定は以下の根拠に基づいて作成されています。

1. **リフレクション解析**: `JudgementAnalyzer`、`ScoreTypeAnalyzer` による `Assembly-CSharp.dll` の型構造解析
2. **メソッドフック**: Harmony パッチを通じた実際の呼び出しメソッドシグネチャの確認
3. **フィールドアクセス**: リフレクションによるフィールドの読み書きからデータ構造を推定
4. **ログ解析**: デバッグモードで出力されるログから動作フローを把握

---

## 注意事項

- このドキュメントは**推定**であり、実際のゲームコードと異なる場合があります。
- ゲームアップデート時に構造が変更される可能性があります。
- 一部のメソッドやフィールドは `private` であるため、正確な構造を確認できない場合があります。
- 実際の実装では Unity のコルーチンやイベントシステム等が使用されている可能性があります。

---

## 参考資料

- ScoreBlacker MOD ソースコード
- MelonLoader ログ出力
- Harmony パッチ解析結果
