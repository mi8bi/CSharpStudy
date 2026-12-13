namespace CSharpStudy;

public static class PatternMatchingSample
{
    public static void Run()
    {
        Console.WriteLine("--- モダンC#: パターンマッチング ---");

        WorkItem?[] items =
        [
            new(1, "完了タスク", Priority: 1, IsDone: true),
            new(2, "緊急バグ修正", Priority: 5, IsDone: false),
            new(3, "通常タスク", Priority: 2, IsDone: false),
            null
        ];

        foreach (var item in items)
        {
            string label = Classify(item);
            Console.WriteLine(label);
        }
    }

    private static string Classify(WorkItem? item) => item switch
    {
        null => "[未設定] アイテムが null です",
        { IsDone: true } => $"[完了] #{item.Id} {item.Title}",
        { Priority: >= 4, IsDone: false } => $"[高優先度・未完了] #{item.Id} {item.Title} (優先度:{item.Priority})",
        { Priority: > 0 and < 4 } w => $"[通常] #{w.Id} {w.Title} (優先度:{w.Priority})",
        _ => $"[その他] #{item.Id} {item.Title}"
    };

    public sealed record WorkItem(int Id, string Title, int Priority, bool IsDone);
}