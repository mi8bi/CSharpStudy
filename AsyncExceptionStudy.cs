namespace CSharpStudy
{
    internal static class AsyncExceptionStudy
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("=== 12-2. 非同期処理と Task.WhenAll の例外処理 ===");

            // 1. 単一タスクの例外捕捉
            try
            {
                await ThrowAfterDelayAsync("SingleTask", 200, "単一タスクの失敗");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"[単一捕捉] {ex.Message}");
            }

            Console.WriteLine();

            // 2. Task.WhenAll で複数タスクが例外を出した場合の挙動
            Task whenAllTask = Task.WhenAll(
                ThrowAfterDelayAsync("Worker-1", 150, "Worker-1 でエラー"),
                ThrowAfterDelayAsync("Worker-2", 300, "Worker-2 でエラー"),
                SuccessAfterDelayAsync("Worker-3", 250)
            );

            try
            {
                await whenAllTask;
            }
            catch (Exception ex)
            {
                // await で飛んでくるのは最初の1つの例外
                Console.WriteLine($"[WhenAll の await で捕捉された例外] {ex.GetType().Name}: {ex.Message}");

                // whenAllTask.Exception を見ると、発生した全例外（AggregateException）を確認できる
                if (whenAllTask.Exception is not null)
                {
                    Console.WriteLine($"[発生した全例外数] {whenAllTask.Exception.InnerExceptions.Count} 件");
                    foreach (Exception inner in whenAllTask.Exception.InnerExceptions)
                    {
                        Console.WriteLine($"  - {inner.GetType().Name}: {inner.Message}");
                    }
                }
            }
        }

        private static async Task ThrowAfterDelayAsync(string name, int delayMs, string message)
        {
            await Task.Delay(delayMs);
            throw new InvalidOperationException($"[{name}] {message}");
        }

        private static async Task SuccessAfterDelayAsync(string name, int delayMs)
        {
            await Task.Delay(delayMs);
            Console.WriteLine($"  -> {name} は正常終了しました。");
        }
    }
}