namespace CSharpStudy;

public static class NullableReferenceSample
{
    public static void Run()
    {
        Console.WriteLine("--- モダンC#: Null許容参照型 (NRT) ---");

        UserProfile?[] profiles =
        [
            new("taro", "  Taro Yamada  "),
            new("hanako", null),
            null
        ];

        foreach (var profile in profiles)
        {
            // ?. で null 安全にアクセスし、?? で既定値にフォールバック
            string displayName = profile?.DisplayName?.Trim();
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = profile?.UserName ?? "ゲスト";
            }

            Console.WriteLine($"表示名: {displayName}");
        }

        // ??= の例：未設定なら既定値を代入
        string? theme = null;
        theme ??= "Dark";
        theme ??= "Light"; // すでに "Dark" なので上書きされない
        Console.WriteLine($"テーマ: {theme}");

        // ! の例：辞書に確実に存在すると分かっている前提での取得（存在しない場合は例外）
        var map = new Dictionary<string, string> { ["winui"] = "WinUI 3" };
        string uiFramework = map["winui"]!;
        Console.WriteLine($"対象UI: {uiFramework}");
    }

    public sealed record UserProfile(string UserName, string? DisplayName);
}