[한국어](../판정조작모드/README.md) · [English](../판정조작모드-en/README.md) · [日本語](../판정조작모드-ja/README.md) · [简体中文](../판정조작모드-zh-CN/README.md)

> このドキュメントは韓国語版の翻訳です。

# ScoreBlacker

Sixtar Gate STARTRAIL 用の MelonLoader MOD であり、スコアシステムを解析・操作するためのツールです。

## 概要

この MOD は Harmony パッチを使用してゲームのスコア計算システムをフックし、スコアの増加量を制限された刻み幅（`0.01` ずつ）に操作し、すべての判定を Perfect に強制変換する機能を提供します。

## 主な機能

### 1. スコア操作
- **制限されたスコア増加**: 元のスコア増加量を `0.01` ずつだけ増えるように制限
- **判定の強制変換**: すべての判定（Great、Good、Miss など）を自動で Perfect に変換
- **スコアフィールドの直接書き換え**: `JudgeScore`、`Score` プロパティおよび関連フィールドを操作後の値で上書き

### 2. 結果記録のブロック
- **ベスト／ローカル保存のブロック**: `ManagerResult.ComparePlayResultHighScore` をブロックし、ベストスコア、フルコンボ、最高ランクの更新および `SavePlayData` の呼び出しを防止
- **サーバーランキング送信のブロック**: `ManagerResult.PostRequestPlayResult` をブロックし、`LyrebirdServer.PostUserScore` の呼び出しを防止
- **グローバルブロックポリシー**: 現在のバージョンでは条件ゲートなしで、MOD が有効な間は結果保存とランキング送信を常にブロック

### 3. シーン解析
- **プレイシーン解析**: `"Play"` シーンのロード時に Score 関連オブジェクトを自動検索して出力
- **型解析**: `Assembly-CSharp.dll` からスコア関連の型・メソッド・フィールドを自動検索
- **判定システム解析**: `RG_PS_Judgement` 型の詳細解析（フィールド、メソッド、判定タイプ enum）

### 4. キーボードショートカット
- **ESC 1 回**: `RG_PS_Pause.Show()` と `Start()` メソッドを強制呼び出し
- **ESC 2 回**（0.5 秒以内）: `RG_PS_Pause.Close()` メソッドを強制呼び出し
- **1 キー**: `Show()` と `Start()` メソッドを強制呼び出し

## プロジェクト構成

### コアクラス

#### `SceneDetector.cs`（メイン MOD）
- MelonLoader MOD エントリポイント
- Harmony パッチの適用と管理
- キーボード入力処理（ESC、`1` キー）
- シーンロードイベント処理
- スコア操作設定の管理（`ScoreMultiplier`、`AdditionalScore`、`DebugMode`）

#### `ScorePatches.cs`（スコアパッチ）
- `AddStarlightScore`: スターライトスコア加算メソッドをフック
- `CalculateJudgeScore`: 判定スコア計算メソッドをフック
- `OnScoreUpdated`: スコア更新メソッドをフック（コアロジック）
  - 判定を Perfect に強制変更
  - スコア増加を `0.01` ずつに制限
  - `JudgeScore` フィールドを直接書き換え
- `Score` / `JudgeScore` プロパティ getter をフック
- `AddCombo`: コンボ加算メソッドをフック

#### `JudgePatches.cs`（判定パッチ）
- `JudgeAction`: 判定アクションメソッドをフック
  - Postfix で全判定を Perfect に変更
  - 判定情報をログ出力
- `JudgeDivergence`: 判定分岐メソッドをフック
- `TryJudgeShortNote`: ショートノーツ判定メソッドをフック

#### `WidgetPatches.cs`（UI ウィジェットパッチ）
- `PlayWidget.OnGetScore`: UI へのスコア表示時をフック
- `RG_Scoreboard.InterpolateToScore`: スコアボードのスコア補間をフック
- `HighscoreMeter.OnGetScore`: ハイスコアメーターのスコアをフック
- 汎用フックメソッド:
  - `GenericIntPrefix`: `int` パラメータ 1 個のメソッドをフック
  - `GenericFloatPrefix`: `float` パラメータ 1 個のメソッドをフック
  - `GenericInt2Prefix`: `int` パラメータ 2 個のメソッドをフック
  - `GenericFloat2Prefix`: `float` パラメータ 2 個のメソッドをフック

#### `ResultPatches.cs`（結果記録のブロック）
- `ManagerResult.ComparePlayResultHighScore`: ベストスコア、フルコンボ、最高ランクの更新およびローカル保存をブロック
- `ManagerResult.PostRequestPlayResult`: サーバーランキング送信をブロック
- ブロック時のログ:
  - `[결과 차단] 베스트/로컬 저장 갱신을 차단했습니다.`（ベスト／ローカル保存の更新をブロック）
  - `[결과 차단] 서버 랭킹 제출을 차단했습니다.`（サーバーランキング送信をブロック）

### 解析ユーティリティクラス

#### `SceneAnalyzer.cs`
- プレイシーンで `"Score"` を含むオブジェクトを再帰的に検索
- オブジェクトパス、コンポーネント情報を出力
- 他の Analyzer を呼び出して詳細解析を実行

#### `JudgementAnalyzer.cs`
- `RG_PS_Judgement` 型の詳細解析:
  - すべてのフィールドを出力
  - スコア関連メソッドの詳細解析
  - 判定関連メソッドの詳細解析
  - `JudgeCounter` 型の解析
  - 判定タイプ enum の解析（Perfect、Great、Good など）

#### `ScoreTypeAnalyzer.cs`
- `"Score"` を含むすべての型を検索
- スコア管理関連の型を検索（`Manager`、`Judgement` など）
- 型のメソッド、フィールド、プロパティを出力

#### `PauseButtonsAnalyzer.cs`
- `RhythmGame.Play.PauseButtons` 型を解析
- Pause UI 関連の型を検索・解析

## 動作原理

### 1. 初期化処理
1. `SceneDetector.OnInitializeMelon()` で Harmony パッチを適用
2. `ApplyScorePatches()` でスコア関連メソッドを自動検索してフック
3. 汎用スコアメソッドを検索（`ApplyGenericScorePatches`）

### 2. スコア操作ロジック
1. **OnScoreUpdated Prefix**:
   - `JudgeCounter` の `judgeCount` 配列で Perfect 以外の判定をすべて `0` に設定
   - Perfect インデックス（`0`）にすべての判定数を合算
   - `JudgeScore` フィールドから元のスコアを読み取り
   - 元のスコアが `0.1` 以上増加していれば `LastManipulatedScore` を `0.01` 増加
   - パラメータ `__0` を操作後の値に置換
   - `JudgeScore` フィールドを直接書き換え

2. **OnScoreUpdated Postfix**:
   - `JudgeScore` フィールドが元の値に戻っていないか確認
   - 操作後の値で再度書き換え
   - その他の Score 関連フィールドも書き換え

3. **プロパティ Getter フック**:
   - `Score` / `JudgeScore` プロパティの読み取り時に操作後の値を返却

### 3. 判定の強制変更
- `JudgeAction` Postfix と `OnScoreUpdated` Prefix において:
  - `JudgeCounter` の `judgeCount` 配列を読み取り
  - インデックス `1` 以上（Perfect 以外の判定）の値をすべて `0` に設定
  - インデックス `0`（Perfect）にすべての判定数を合算

### 4. 汎用メソッドフック
- `Assembly-CSharp.dll` のすべての型を検索
- メソッド名に `"Score"` が含まれるか、パラメータ名に `"score"` が含まれるメソッドを自動フック
- パラメータ型（`int`/`float`）に応じて適切な汎用フックメソッドを選択

## 設定

### `SceneDetector` 静的フィールド
- `ScoreMultiplier` (`float`): スコア倍率（デフォルト: `1.0f`）
- `AdditionalScore` (`float`): 追加スコア（デフォルト: `0.0f`）
- `DebugMode` (`bool`): デバッグモード有効化フラグ（デフォルト: `false`）
- `LastManipulatedScore` (`float`): 操作後スコアの追跡値（`0.01` ずつ増加）

## ビルド

### 必要環境
- Visual Studio 2022 (MSBuild)
- .NET Framework 4.7.2
- MelonLoader（ゲームインストールフォルダに導入が必要）
- Harmony（MelonLoader に同梱）

### ビルド方法
1. **通常ビルド**: `build.bat` を実行
2. **クリーンビルド**: `clean_build.bat` を実行

ビルド出力: `scoreblacker\bin\Debug\scoreblacker.dll`

### インストール
1. ビルドした `scoreblacker.dll` をゲームの `Mods` フォルダにコピー
2. ゲーム起動時に MelonLoader が自動でロード

## フック対象メソッド一覧

### `RG_PS_Judgement` クラス
- `AddStarlightScore(float)`
- `CalculateJudgeScore(float)` (private)
- `OnScoreUpdated(int)` (private)
- `AddCombo(int)` (private)
- `JudgeAction()`
- `JudgeDivergence()`
- `TryJudgeShortNote()`
- `Score` プロパティ getter
- `JudgeScore` プロパティ getter

### UI ウィジェットクラス
- `PlayWidget.OnGetScore(int)`
- `PlayWidget.OnGetScore(int, int)`
- `RG_Scoreboard.InterpolateToScore(int)`
- `HighscoreMeter.OnGetScore(int)`

### Result クラス
- `ManagerResult.ComparePlayResultHighScore(PlayResult)`
- `ManagerResult.PostRequestPlayResult()`

### 汎用フック
- `Assembly-CSharp.dll` 内のすべてのスコア関連メソッドを自動検索してフック

## ログ出力

### デバッグモード (`DebugMode = true`)
- フックした全メソッドの呼び出しログ
- スコア変更履歴
- 判定情報
- フィールド書き換え履歴

### 静音モード (`DebugMode = false`, デフォルト)
- 主要な動作のみログ出力
- スパム防止のため最小限のログに抑制

## 注意事項

1. **ゲームバージョン互換性**: ゲームアップデート時に `Assembly-CSharp.dll` の型構造が変更される可能性があります
2. **記録ブロックポリシー**: 現在の MOD は有効な間、結果保存、ベスト更新、サーバーランキング送信を常にブロックします
3. **デバッグモード**: 有効化すると大量のログが出力され、パフォーマンスに影響する可能性があります

## ライセンス

このプロジェクトは教育および研究目的で作成されました。
