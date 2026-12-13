namespace CSharpStudy;

public static class DelegateSample
{
    public static void Run()
    {
        Console.WriteLine("--- Step 1: デリゲート (Func / Action) ---");

        // 戻り値あり: 引数 int -> 戻り値 string
        Func<int, string> formatPriority = p => p switch
        {
            >= 4 => $"高 ({p})",
            > 0 => $"中 ({p})",
            _ => $"低 ({p})"
        };

        Console.WriteLine($"優先度表示: {formatPriority(5)}");

        // 戻り値なし: 複数処理を += で連結できる（マルチキャスト）
        Action<string> notify = msg => Console.WriteLine($"[Log] {msg}");
        notify += msg => Console.WriteLine($"[UI通知] {msg}");

        notify("データの読み込みが完了しました");
    }
}