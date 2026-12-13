namespace CSharpStudy;

public static class EventSample
{
    public static void Run()
    {
        Console.WriteLine("--- Step 2: event ---");

        var saver = new DocumentSaver();

        Action<string> onSavedHandler = docName =>
            Console.WriteLine($"[ステータスバー] \"{docName}\" を保存しました");

        // 外部からは += と -= で購読・解除を行う
        saver.DocumentSaved += onSavedHandler;
        saver.DocumentSaved += docName =>
            Console.WriteLine($"[ログ] 保存イベント検知: {docName}");

        saver.Save("Notes.md");

        // 購読解除（-=）
        saver.DocumentSaved -= onSavedHandler;
        Console.WriteLine("--- ステータスバー通知を解除後 ---");

        saver.Save("Todo.md");

        // 以下のように外部から直接呼ぶとコンパイルエラーになる（カプセル化されているため）
        // saver.DocumentSaved?.Invoke("外部から勝手に発火");
    }

    private sealed class DocumentSaver
    {
        // 外部には += / -= のみ公開されるイベント
        public event Action<string>? DocumentSaved;

        public void Save(string fileName)
        {
            Console.WriteLine($"[DocumentSaver] {fileName} を書き込み中...");

            // 購読者がいる場合のみ安全に発火
            DocumentSaved?.Invoke(fileName);
        }
    }
}