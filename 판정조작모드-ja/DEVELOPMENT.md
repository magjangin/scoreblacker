[한국어](../판정조작모드/DEVELOPMENT.md) · [English](../판정조작모드-en/DEVELOPMENT.md) · [日本語](../판정조작모드-ja/DEVELOPMENT.md) · [简体中文](../판정조작모드-zh-CN/DEVELOPMENT.md)

> このドキュメントは韓国語版の翻訳です。

# ScoreBlacker 開発ガイド

## 開発環境のセットアップ

### 必須要件

1. **Visual Studio 2019 以上**
   - C# 7.3 以上をサポート
   - .NET Framework 4.7.2

2. **MelonLoader**
   - ScoreBlacker の基盤プラットフォーム
   - ゲーム MOD の読み込みおよび Harmony パッチをサポート
   - [MelonLoader 公式サイト](https://melonwiki.xyz/)

3. **Harmony ライブラリ**
   - MelonLoader に同梱
   - IL レベルのメソッドパッチをサポート

4. **Sixtar Gate STARTRAIL**
   - 対象ゲーム
   - 最新バージョンへのアップデートが必要

### 開発環境構築手順

```text
1. プロジェクトをクローン／ダウンロード
2. scoreblacker.sln を開く (Visual Studio)
3. パッケージを復元
4. ビルド構成を設定 (Debug/Release)
5. コンパイルして DLL を生成
6. MelonLoader Mods フォルダに配置
7. ゲームを起動してテスト
```

## ビルドプロセス

### ビルドスクリプト

#### `build.bat` (Windows)
```batch
@echo off
:: Release ビルド
msbuild scoreblacker.sln /p:Configuration=Release /p:Platform=AnyCPU

:: DLL 出力
echo Build completed. Check bin\Release\ for DLL
pause
```

#### `clean_build.bat` (Windows)
```batch
@echo off
:: 既存ビルド出力を削除
rmdir /s /q bin obj

:: クリーンビルドを実行
msbuild scoreblacker.sln /p:Configuration=Release /p:Platform=AnyCPU /t:Clean,Build

echo Clean build completed
pause
```

### ビルド手順

1. **開発版ビルド (Debug)**
   ```text
   Visual Studio で F5 を押す（または Build > Build Solution）
   ```

2. **配布版ビルド (Release)**
   ```text
   Visual Studio で Configuration を Release に変更
   Build > Build Solution
   ```

3. **配置**
   ```text
   bin\Release\scoreblacker.dll を MelonLoader Mods フォルダへコピー
   ```

## コード構造およびコーディング規約

### 命名規則

```csharp
// クラス: PascalCase
public class ScorePatches { }

// メソッド: PascalCase
public static bool Prefix(...) { }

// プロパティ: PascalCase
public static float ScoreMultiplier { get; set; }

// ローカル変数、パラメータ: camelCase
float adjustedScore = originalScore * multiplier;

// 定数: UPPER_SNAKE_CASE
private const float SCORE_INCREMENT = 0.01f;

// private フィールド: _camelCase (または camelCase)
private float _lastManipulatedScore = 0f;
```

### コードスタイル

#### インデント
```csharp
// 4 スペースまたはタブを使用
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

#### コメント記述
```csharp
// 単一行コメント
/// <summary>
/// メソッド／クラスに対する XML ドキュメント
/// </summary>
public void Method()
{
    // コードの説明
    int value = 0;
}
```

#### メソッドの長さ
- 推奨: 50 行以下
- 長いメソッドは複数のメソッドに分割
- 各メソッドは単一責務を維持

## Harmony パッチの手法

### パッチの種類

#### 1. Prefix（メソッド実行前）
```csharp
public static bool Prefix(ref int score)
{
    // メソッド実行前の処理
    score = score * 2; // スコアを 2 倍に
    
    return true;  // true: 元のメソッドを実行, false: 元のメソッドをスキップ
}
```

**活用例**:
- パラメータの前処理
- 条件付き実行制御
- 早期リターン (`return false`)

#### 2. Postfix（メソッド実行後）
```csharp
public static void Postfix(ref int __result)
{
    // メソッド実行後の処理
    __result = __result + 100; // 戻り値に 100 を加算
}
```

**活用例**:
- 戻り値の変更
- 副作用の処理
- ログ出力／監視

#### 3. Transpiler（IL コードの書き換え - 高度）
```csharp
public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
{
    // IL コードを書き換え (高度な技術)
    // ほとんど使用しない
}
```

### パッチ適用パターン

#### パターン 1: シンプルな Prefix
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

#### パターン 2: 複合 Prefix + Postfix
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

#### パターン 3: 動的メソッド検索およびパッチ適用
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

## デバッグ手法

### 1. コンソールログ出力
```csharp
MelonLogger.Msg("情報メッセージ");
MelonLogger.Warning("警告メッセージ");
MelonLogger.Error("エラーメッセージ");
```

### 2. ブレークポイントとステップ実行
```text
Visual Studio で F9 でブレークポイントを設定
F10 でステップオーバー（1 行ずつ実行）
F11 で関数内部へステップイン
```

### 3. メモリ検査
```csharp
// フィールド値を確認
var value = __instance.GetType()
    .GetField("_fieldName", AccessTools.all)
    ?.GetValue(__instance);
    
MelonLogger.Msg($"Field value: {value}");
```

### 4. 詳細ログ出力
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

## テスト戦略

### 単体テスト
- 個別メソッドの動作検証
- Prefix/Postfix ロジックのテスト

### 結合テスト
```text
ローカルモードで:
1. ゲーム起動
2. 楽曲プレイ
3. スコア確認
4. 判定確認
5. UI 更新確認
```

### リグレッションテスト
```text
各バージョン更新後:
1. 既存機能が正常に動作するか確認
2. パフォーマンス低下の有無を確認
3. クラッシュ発生の有無を確認
```

## 配布およびリリース

### バージョニング
```text
MAJOR.MINOR.PATCH
1.2.3

- MAJOR: 大きな機能追加／変更
- MINOR: 小さな機能追加
- PATCH: バグ修正
```

### リリースチェックリスト
```text
☐ 全機能のテスト完了
☐ バグ修正の確認
☐ バージョン番号の更新
☐ CHANGELOG.md の作成
☐ Release ビルドの実行
☐ DLL ファイルへの署名（オプション）
☐ 配布および告知
```

## 一般的なトラブルシューティング

### パッチが適用されない
```text
1. メソッド名を確認（AccessTools.Method で正確な名前を使用）
2. 型名を確認（名前空間を含むフルパス）
3. パラメータシグネチャを確認
4. コンソールログで "Patching failed" メッセージを確認
```

### `NullReferenceException`
```text
1. __instance チェック: if (__instance == null) return;
2. フィールド初期化を確認
3. リフレクション結果の null チェック
4. Null 条件演算子 (?) を使用
```

### パフォーマンス低下
```text
1. Prefix/Postfix ロジックを簡素化
2. 不要なリフレクションを削除
3. ログ出力レベルを下げる
4. メソッドキャッシュを使用
```

## 学習資料

### 公式ドキュメント
- [MelonLoader ドキュメント](https://melonwiki.xyz/)
- [Harmony ガイド](https://harmony.pardeike.net/)
- [C# 公式ドキュメント](https://docs.microsoft.com/ja-jp/dotnet/csharp/)

### 高度なトピック
- IL (Intermediate Language) の理解
- リフレクションの高度なテクニック
- メモリ管理と最適化
