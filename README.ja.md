[한국어](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [简体中文](README.zh-CN.md)

> この文書は韓国語 README の翻訳です。リンク先のドキュメントは韓国語で書かれています。

# ScoreBlacker

Sixtar Gate: STARTRAIL 向けの MelonLoader MOD で、スコアシステムを解析・操作するためのツールです。

## 概要

この MOD は Harmony パッチを使ってゲームのスコア計算システムをフックし、スコアを制限された増加量（0.01 ずつ）で操作し、すべての判定を Perfect に強制変更する機能を提供します。

## 主な機能

### 1. スコア操作
- **制限されたスコア増加**: 元のスコア増加量を 0.01 ずつしか増えないように制限
- **判定の強制変更**: すべての判定（Great、Good、Miss など）を自動で Perfect に変更
- **スコアフィールドの直接変更**: JudgeScore、Score プロパティと関連フィールドを操作後の値で上書き

### 2. リザルト記録のブロック
- **ベスト／ローカル保存のブロック**: `ManagerResult.ComparePlayResultHighScore` をブロックし、ハイスコア・フルコンボ・最高ランクの更新と `SavePlayData` の呼び出しを防止
- **サーバーランキング送信のブロック**: `ManagerResult.PostRequestPlayResult` をブロックし、`LyrebirdServer.PostUserScore` の呼び出しを防止
- **全体ブロックポリシー**: 現在のバージョンは条件ゲートなしで、MOD が有効な間はリザルトの保存とランキング送信を常にブロック

### 3. シーン解析
- **プレイシーン解析**: 「Play」シーンの読み込み時に Score 関連オブジェクトを自動で検索して出力
- **型解析**: Assembly-CSharp.dll からスコア関連の型・メソッド・フィールドを自動で検索
- **判定システム解析**: RG_PS_Judgement 型の詳細解析（フィールド、メソッド、判定タイプの enum）

### 4. キーボードショートカット
- **ESC を 1 回**: `RG_PS_Pause.Show()` と `Start()` メソッドを強制的に呼び出し
- **ESC を 2 回**（0.5 秒以内）: `RG_PS_Pause.Close()` メソッドを強制的に呼び出し
- **1 キー**: `Show()` と `Start()` メソッドを強制的に呼び出し

### 5. ローカルモード（Local Mode）
- **オフラインプレイ**: インターネット接続なしでゲームを実行可能
- **テスト環境**: MOD の機能を安全にテストできる隔離された環境
- **デバッグモード**: すべての変更内容を詳細にログ出力して解析可能
- **開発の利便性**: 素早い反復テストと機能の検証

詳しくは[ローカルモードガイド](판정조작모드/LOCAL_MODE.md)を参照してください。

## プロジェクト構成

### 中核クラス

#### `SceneDetector.cs`（メイン MOD）
- MelonLoader MOD のエントリーポイント
- Harmony パッチの適用と管理
- キーボード入力の処理（ESC、1 キー）
- シーン読み込みイベントの処理
- スコア操作設定の管理（`ScoreMultiplier`、`AdditionalScore`、`DebugMode`）

#### `ScorePatches.cs`（スコアパッチ）
- `AddStarlightScore`: スターライトスコアを加算するメソッドをフック
- `CalculateJudgeScore`: 判定スコアを計算するメソッドをフック
- `OnScoreUpdated`: スコアを更新するメソッドをフック（中核ロジック）
  - 判定を Perfect に強制変更
  - スコアが 0.01 ずつしか増えないように制限
  - JudgeScore フィールドを直接変更
- `Score` / `JudgeScore` プロパティの getter をフック
- `AddCombo`: コンボを加算するメソッドをフック

#### `JudgePatches.cs`（判定パッチ）
- `JudgeAction`: 判定アクションのメソッドをフック
  - Postfix ですべての判定を Perfect に変更
  - 判定情報をログ出力
- `JudgeDivergence`: 判定分岐のメソッドをフック
- `TryJudgeShortNote`: 短いノーツの判定メソッドをフック

#### `WidgetPatches.cs`（UI ウィジェットパッチ）
- `PlayWidget.OnGetScore`: UI にスコアを表示するときにフック
- `RG_Scoreboard.InterpolateToScore`: スコアボードのスコア補間をフック
- `HighscoreMeter.OnGetScore`: ハイスコアメーターのスコアをフック
- 汎用フックメソッド:
  - `GenericIntPrefix`: int パラメータが 1 つのメソッドをフック
  - `GenericFloatPrefix`: float パラメータが 1 つのメソッドをフック
  - `GenericInt2Prefix`: int パラメータが 2 つのメソッドをフック
  - `GenericFloat2Prefix`: float パラメータが 2 つのメソッドをフック

#### `ResultPatches.cs`（リザルト記録のブロック）
- `ManagerResult.ComparePlayResultHighScore`: ベストスコア・フルコンボ・最高ランクの更新とローカル保存をブロック
- `ManagerResult.PostRequestPlayResult`: サーバーランキングへの送信をブロック
- ブロック時のログ:
  - `[결과 차단] 베스트/로컬 저장 갱신을 차단했습니다.`（「[リザルトブロック] ベスト／ローカル保存の更新をブロックしました。」）
  - `[결과 차단] 서버 랭킹 제출을 차단했습니다.`（「[リザルトブロック] サーバーランキングへの送信をブロックしました。」）

### 解析ユーティリティクラス

#### `SceneAnalyzer.cs`
- プレイシーンで「Score」を含むオブジェクトを再帰的に検索
- オブジェクトのパスとコンポーネント情報を出力
- 他の Analyzer を呼び出して詳細な解析を実行

#### `JudgementAnalyzer.cs`
- `RG_PS_Judgement` 型の詳細解析:
  - すべてのフィールドを出力
  - スコア関連メソッドの詳細解析
  - 判定関連メソッドの詳細解析
  - JudgeCounter 型の解析
  - 判定タイプ enum の解析（Perfect、Great、Good など）

#### `ScoreTypeAnalyzer.cs`
- 「Score」を含むすべての型を検索
- スコア管理関連の型を検索（Manager、Judgement など）
- 型のメソッド・フィールド・プロパティを出力

#### `PauseButtonsAnalyzer.cs`
- `RhythmGame.Play.PauseButtons` 型の解析
- Pause UI 関連の型の検索と解析

## 動作の仕組み

### 1. 初期化の流れ
1. `SceneDetector.OnInitializeMelon()` で Harmony パッチを適用
2. `ApplyScorePatches()` でスコア関連メソッドを自動で検索してフック
3. 汎用スコアメソッドの検索（`ApplyGenericScorePatches`）

### 2. スコア操作のロジック
1. **OnScoreUpdated Prefix**:
   - JudgeCounter の judgeCount 配列で Perfect 以外の判定をすべて 0 に設定
   - Perfect のインデックス（0）にすべての判定を加算
   - JudgeScore フィールドから元のスコアを読み取り
   - 元のスコアが 0.1 以上増えていれば `LastManipulatedScore` を 0.01 増加
   - パラメータ `__0` を操作後の値に置き換え
   - JudgeScore フィールドを直接変更

2. **OnScoreUpdated Postfix**:
   - JudgeScore フィールドが元の値に戻っていないかを確認
   - 操作後の値で再び変更
   - 他の Score 関連フィールドも変更

3. **プロパティ getter のフック**:
   - `Score` / `JudgeScore` プロパティを読み取るときに操作後の値を返す

### 3. 判定の強制変更
- `JudgeAction` の Postfix と `OnScoreUpdated` の Prefix で:
  - JudgeCounter の `judgeCount` 配列を読み取り
  - インデックス 1 以上（Perfect 以外の判定）の値をすべて 0 に設定
  - インデックス 0（Perfect）にすべての判定を加算

### 4. 汎用メソッドのフック
- Assembly-CSharp.dll のすべての型を検索
- メソッド名に「Score」を含む、またはパラメータ名に「score」を含むメソッドを自動でフック
- パラメータの型（int/float）に応じて適切な汎用フックメソッドを選択

## 設定

### `SceneDetector` の静的フィールド
- `ScoreMultiplier`（float）: スコア倍率（デフォルト: 1.0f）
- `AdditionalScore`（float）: 追加スコア（デフォルト: 0.0f）
- `DebugMode`（bool）: デバッグモードを有効にするかどうか（デフォルト: false）
- `LastManipulatedScore`（float）: 操作後のスコアを追跡（0.01 ずつ増加）

## ビルド

### 必要環境
- Visual Studio 2022（MSBuild）
- .NET Framework 4.7.2
- MelonLoader（ゲームのインストールフォルダへのインストールが必要）
- Harmony（MelonLoader に同梱）

### ビルド方法
1. **通常ビルド**: `build.bat` を実行
2. **クリーンビルド**: `clean_build.bat` を実行

ビルド出力: `scoreblacker\bin\Debug\scoreblacker.dll`

### インストール
1. ビルドした `scoreblacker.dll` をゲームの `Mods` フォルダにコピー
2. ゲームを起動すると MelonLoader が自動で読み込み

## フックしたメソッドの一覧

### RG_PS_Judgement クラス
- `AddStarlightScore(float)`
- `CalculateJudgeScore(float)`（private）
- `OnScoreUpdated(int)`（private）
- `AddCombo(int)`（private）
- `JudgeAction()`
- `JudgeDivergence()`
- `TryJudgeShortNote()`
- `Score` プロパティの getter
- `JudgeScore` プロパティの getter

### UI ウィジェットクラス
- `PlayWidget.OnGetScore(int)`
- `PlayWidget.OnGetScore(int, int)`
- `RG_Scoreboard.InterpolateToScore(int)`
- `HighscoreMeter.OnGetScore(int)`

### Result クラス
- `ManagerResult.ComparePlayResultHighScore(PlayResult)`
- `ManagerResult.PostRequestPlayResult()`

### 汎用フック
- Assembly-CSharp.dll 内のすべてのスコア関連メソッドを自動で検索してフック

## ログ

### デバッグモード（`DebugMode = true`）
- フックしたすべてのメソッドの呼び出しログ
- スコアの変更履歴
- 判定情報
- フィールドの変更履歴

### サイレントモード（`DebugMode = false`、デフォルト）
- 中核的な動作のみログを出力
- スパムを防ぐための最小限のログ

## 注意事項

1. **ゲームバージョンの互換性**: ゲームのアップデートにより Assembly-CSharp.dll の型構造が変わる可能性があります
2. **記録ブロックポリシー**: 現在の MOD は、有効な間はリザルトの保存、ベストの更新、サーバーランキングへの送信を常にブロックします
3. **デバッグモード**: 有効にすると大量のログが出力され、パフォーマンスに影響する可能性があります

## ライセンス

このプロジェクトは教育および研究目的で制作されました。

## 拡張ドキュメント

このプロジェクトについてのより詳しい情報は、次のドキュメントを参照してください:

- **[ローカルモードガイド](판정조작모드/LOCAL_MODE.md)**: ローカルモードの設定、使い方、オフラインプレイの方法
- **[アーキテクチャガイド](판정조작모드/ARCHITECTURE.md)**: プロジェクト構成、データフロー、拡張ポイント、パフォーマンスに関する考慮事項
- **[開発ガイド](판정조작모드/DEVELOPMENT.md)**: 開発環境のセットアップ、ビルドプロセス、Harmony によるパッチの手法、デバッグ手法
- **[ゲームコードの推定](판정조작모드/GAME_CODE_ESTIMATION.md)**: ゲームコードのリバースエンジニアリング解析、型構造、メソッドシグネチャ
