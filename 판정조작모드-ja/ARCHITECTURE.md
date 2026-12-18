[한국어](../판정조작모드/ARCHITECTURE.md) · [English](../판정조작모드-en/ARCHITECTURE.md) · [日本語](../판정조작모드-ja/ARCHITECTURE.md) · [简体中文](../판정조작모드-zh-CN/ARCHITECTURE.md)

> このドキュメントは韓国語版の翻訳です。

# ScoreBlacker アーキテクチャガイド

## プロジェクトアーキテクチャ概要

ScoreBlacker は Harmony パッチシステムをベースとしたモジュール式アーキテクチャで設計されています。

```text
┌─────────────────────────────────────────────┐
│         SceneDetector (Entry Point)         │
│  - MOD 初期化とパッチ管理                    │
│  - 入力処理とイベントループ                  │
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

## コアコンポーネント

### 1. `SceneDetector`（メインモジュール）

**役割**: MOD のエントリポイントおよびコーディネーター役

```csharp
public class SceneDetector : MelonMod
{
    // MOD 初期化
    public override void OnInitializeMelon();
    
    // フレーム更新 (入力処理)
    public override void OnUpdate();
    
    // シーンロードイベント処理
    private void OnSceneLoad(int buildIndex, string sceneName);
}
```

**責務**:
- Harmony パッチの適用／管理
- キーボード入力処理（ESC、`1` キー）
- シーンロードイベントの監視
- グローバル設定の管理

### 2. `ScorePatches`（スコア操作モジュール）

**役割**: ゲームのスコア計算システムをフック

```text
ゲームスコアシステム
  ↓ [Prefix Hook]
ScorePatches.OnScoreUpdated()
  - 判定変更 (すべて Perfect に)
  - スコア制限 (0.01 ずつだけ増加)
  - JudgeScore フィールド書き換え
  ↓ [Original メソッド実行]
  ↓ [Postfix Hook]
UI 更新
```

**主要メソッド**:
- `AddStarlightScore`: スターライトスコア加算時にフック
- `CalculateJudgeScore`: 判定スコア計算時にフック
- `OnScoreUpdated`: スコア更新時にフック（中核）
- プロパティ getter フック: `Score`、`JudgeScore`

### 3. `ResultPatches`（結果記録ブロックモジュール）

**役割**: リザルト画面でのローカル記録更新とサーバーランキング送信をブロック

```text
ManagerResult.ComparePlayResultHighScore()
  ↓ [Prefix Hook]
ResultPatches.BlockComparePlayResultHighScore()
  - highScore/fullCombo/rank 更新をブロック
  - SavePlayData 呼び出しをブロック
  ↓ [Original メソッドを実行しない]

ManagerResult.PostRequestPlayResult()
  ↓ [Prefix Hook]
ResultPatches.BlockPostRequestPlayResult()
  - LyrebirdServer.PostUserScore 呼び出しをブロック
  ↓ [Original メソッドを実行しない]
```

現在のポリシーでは条件ゲートなしで、MOD が有効な間は結果保存、ベスト更新、サーバーランキング送信を常にブロックします。

### 4. `JudgePatches`（判定操作モジュール）

**役割**: ゲームの判定システムをフックし、すべての判定を Perfect に変更

```text
ユーザーノーツ入力
  ↓
ゲーム判定システム (Great、Good、Miss などを決定)
  ↓ [Postfix Hook]
JudgePatches.JudgeAction()
  - 判定を Perfect に強制変更
  - 判定ログ出力
  ↓
ゲームスコアシステムに Perfect 判定を伝達
```

**主要メソッド**:
- `JudgeAction`: 判定実行時にフック
- `JudgeDivergence`: 判定分岐処理をフック
- `TryJudgeShortNote`: ショートノーツ判定をフック

### 5. 解析ユーティリティクラス

ゲーム構造を解析・理解するためのツール群:

#### `SceneAnalyzer`
- `"Score"` を含むオブジェクトを検索
- オブジェクト構造をマッピング
- コンポーネント情報を抽出

#### `JudgementAnalyzer`
- `RG_PS_Judgement` 型の詳細解析
- フィールド、メソッド、enum 情報の抽出
- 判定カウンター構造の解析

#### `ScoreTypeAnalyzer`
- スコア関連のすべての型を検索
- 型階層構造の解析
- メソッド／フィールドシグネチャの解析

## データフロー

### スコア操作プロセス

```text
1. ゲーム内でノーツ判定が発生
        ↓
2. JudgePatches.JudgeAction() [Postfix]
   → 判定を Perfect に変更
   → 判定情報をログ出力
        ↓
3. ゲームスコアシステム実行
   (修正された判定でスコア計算)
        ↓
4. ScorePatches.OnScoreUpdated() [Prefix]
   → JudgeCounter 配列操作
     (Perfect 以外を 0 に、Perfect にすべて加算)
   → 元のスコアから JudgeScore を読み取り
   → スコア増加量を制限 (0.01 ずつ)
   → LastManipulatedScore 更新
        ↓
5. 元のメソッドを実行
   (操作されたデータで UI 更新)
```

### 結果記録ブロックプロセス

```text
1. リザルト画面 ManagerResult.Start() 実行
        ↓
2. ComparePlayResultHighScore(playResult) 呼び出し
        ↓
3. ResultPatches.BlockComparePlayResultHighScore() [Prefix]
   → ベスト／ローカル保存更新をブロック
        ↓
4. PostRequestPlayResult() 呼び出し
        ↓
5. ResultPatches.BlockPostRequestPlayResult() [Prefix]
   → サーバーランキング送信をブロック
```

## 拡張ポイント（Extension Points）

### 新しいパッチの追加

```csharp
// 1. 新しいパッチクラスを作成
public class NewPatches
{
    public static void Apply(Harmony harmony)
    {
        // Harmony パッチを定義
        var method = AccessTools.Method(typeof(TargetClass), "TargetMethod");
        var prefix = new HarmonyMethod(typeof(NewPatches), nameof(Prefix));
        harmony.Patch(method, prefix: prefix);
    }
    
    public static bool Prefix(/* parameters */)
    {
        // 処理ロジック
        return true; // 元のメソッドを実行
    }
}

// 2. SceneDetector から呼び出し
private void ApplyPatches(Harmony harmony)
{
    NewPatches.Apply(harmony);
}
```

### 新しい解析ツールの追加

```csharp
public class NewAnalyzer
{
    public static void Analyze()
    {
        // 解析ロジック
        MelonLogger.Msg("Analysis Result...");
    }
}

// OnUpdate で特定キー入力時に呼び出し
if (Input.GetKeyDown(KeyCode.F9))
{
    NewAnalyzer.Analyze();
}
```

## パッチ適用順序

1. **`ScorePatches` 適用**（スコア操作）
2. **`ResultPatches` 適用**（結果保存／ランキングブロック）
3. **`JudgePatches` 適用**（判定変更）
4. **その他パッチ適用**（UI、ウィジェットなど）

この順序は重要です。判定が先に変更されてこそスコア計算が正しく動作します。

## パフォーマンスに関する考慮事項

### 最適化されている部分
- メソッド検索は初期化時のみ実行（フック時は `O(n) → O(1)`）
- Prefix/Postfix は最小限のロジックのみを実行
- 配列操作時は直接アクセスを使用

### パフォーマンスへの影響
- Harmony パッチ: フック呼び出しあたり約 1〜2ms（ごくわずか）
- 解析ツール: 初期ロード時のみ実行
- デバッグログ: 有効化時にわずかなオーバーヘッド

## デバッグガイド

### 問題診断手順

1. **`DebugMode` 有効化**
   ```csharp
   public static bool DebugMode = true;
   ```

2. **コンソールログ確認**
   - パッチ適用状況
   - メソッドフック成功状況
   - 各段階の処理結果

3. **解析ツール実行**
   ```text
   - ESC: ゲーム状態スナップショット
   - F1: Scene 解析
   - F2: Judge システム解析
   ```

4. **コード追跡**
   - `OnScoreUpdated` の実行有無
   - `JudgeCounter` 配列の状態
   - スコア値の変化

## セキュリティと安定性

### 安全なメモリアクセス
- リフレクション使用時の null チェック
- `try-catch` による例外処理
- 不正なオフセットアクセスの防止

### ゲーム安定性
- Prefix でゲーム状態を過度に書き換えない
- 元のメソッドの実行を許容（意図した箇所を除く）
- 例外発生時はログ出力して継続

## マイグレーションガイド

### ゲームバージョンアップデート時

1. **メソッドシグネチャの確認**
   - ターゲットメソッドが依然存在するか確認
   - パラメータ変更の有無を確認

2. **解析ツールの実行**
   ```text
   F2: 新しいメソッド構造を解析
   ```

3. **パッチの更新**
   - 変更されたメソッドに対するパッチを修正
   - 新しいメソッドを追加

4. **テスト**
   ```text
   ローカルモードで機能をテスト
   ```
