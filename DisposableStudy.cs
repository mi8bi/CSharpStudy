namespace CSharpStudy
{
    // 自作のリソース管理クラス例
    public sealed class SimulatedConnection : IDisposable
    {
        public string Name { get; }
        private bool _disposed;

        public SimulatedConnection(string name)
        {
            Name = name;
            Console.WriteLine($"[接続確立] {Name} をオープンしました。");
        }

        public void Execute(bool throwError)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            Console.WriteLine($"[処理実行] {Name} で処理中...");
            if (throwError)
            {
                throw new InvalidOperationException($"{Name} の処理中に例外が発生しました！");
            }
            Console.WriteLine($"[処理完了] {Name} の処理が正常終了しました。");
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return; // 2回目以降の呼び出しは何もしない（冪等性）
            }

            // ここでリソース解放・クリーンアップを行う
            Console.WriteLine($"[リソース解放] {Name} の Dispose() が実行されました。");
            _disposed = true;
        }
    }

    public class DisposableStudy
    {
        public static void Run()
        {
            Console.WriteLine("=== 11-2. using 宣言と IDisposable ===");

            // 1. 例外が発生しても using 宣言のスコープを抜ける際に Dispose() が呼ばれる
            try
            {
                using var conn = new SimulatedConnection("DB-Conn-1");
                conn.Execute(throwError: true);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"[例外キャッチ] {ex.Message}");
            }

            Console.WriteLine();

            // 2. ブロック（{ }）を区切ることで、メソッド終了前でも早期に解放できる
            {
                using var tempConn = new SimulatedConnection("Temp-Conn-2");
                tempConn.Execute(throwError: false);
                Console.WriteLine("--- 内部ブロック終了直前 ---");
            }
            Console.WriteLine("--- 内部ブロックを抜けた後（ここで Dispose 済み） ---");

            Console.WriteLine();

            // 3. 標準ライブラリの IDisposable 例（MemoryStream）
            using var ms = new MemoryStream();
            byte[] data = System.Text.Encoding.UTF8.GetBytes("Hello C#");
            ms.Write(data, 0, data.Length);
            Console.WriteLine($"[MemoryStream] 書き込みバイト数: {ms.Length}");
        }
    }
}