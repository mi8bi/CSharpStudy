namespace CSharpStudy
{
    internal static class AsyncStudy
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("=== 12. 非同期処理（async / await と Task）の基礎 ===");

            // 1. 戻り値ありの非同期処理（Task<string>）を待機
            Console.WriteLine("[開始] 設定データを非同期で取得します...");
            string config = await FetchConfigAsync("AppSettings");
            Console.WriteLine($"[完了] 取得結果: {config}");

            Console.WriteLine();

            // 2. 複数の非同期処理を並行して走らせ、まとめて待つ（Task.WhenAll）
            Console.WriteLine("[開始] 複数タスクを並行実行します...");
            Task<int> job1 = ComputeScoreAsync("Job-A", 80, delayMs: 600);
            Task<int> job2 = ComputeScoreAsync("Job-B", 95, delayMs: 400);

            // ここで await すると、job1 と job2 が両方終わるまで待機する
            int[] scores = await Task.WhenAll(job1, job2);
            Console.WriteLine($"[完了] Job-A: {scores[0]}点, Job-B: {scores[1]}点");
        }

        private static async Task<string> FetchConfigAsync(string sectionName)
        {
            // Task.Delay はスレッドをブロックせず指定ミリ秒待機する非同期メソッド
            await Task.Delay(500);
            return $"[{sectionName}] Mode=Release, Retry=3";
        }

        private static async Task<int> ComputeScoreAsync(string name, int baseScore, int delayMs)
        {
            Console.WriteLine($"  -> {name} 処理中...");
            await Task.Delay(delayMs);
            Console.WriteLine($"  <- {name} 終了");
            return baseScore;
        }
    }
}