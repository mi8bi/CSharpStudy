using System;
using System.IO;

namespace CSharpStudy
{
    public class RethrowStudy
    {
        public static void Run()
        {
            Console.WriteLine("=== 11-3. 再スロー（throw;）と innerException ===");

            // 1. throw; で元の発生箇所（スタックトレース）を残す例
            try
            {
                OuterMethodForRethrow();
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("[throw; の結果]");
                Console.WriteLine($"メッセージ: {ex.Message}");
                Console.WriteLine("スタックトレース（InnerMethodForRethrow が含まれるか確認）:");
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine();

            // 2. innerException で下位の例外を包んで上位へ伝える例
            try
            {
                LoadPortSetting("not-a-number");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("[innerException の結果]");
                Console.WriteLine($"上位の例外: {ex.GetType().Name} - {ex.Message}");
                if (ex.InnerException is not null)
                {
                    Console.WriteLine($"根本原因（InnerException）: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
                }
            }
        }

        private static void OuterMethodForRethrow()
        {
            try
            {
                InnerMethodForRethrow();
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("[OuterMethod] 例外を検知。ログ出力などをした後、throw; で再スローします。");
                throw; // 元のスタックトレースを維持したまま再スロー（throw ex; にしない）
            }
        }

        private static void InnerMethodForRethrow()
        {
            int zero = 0;
            _ = 10 / zero; // ここで DivideByZeroException が発生
        }

        private static void LoadPortSetting(string rawValue)
        {
            try
            {
                int port = int.Parse(rawValue); // ここで FormatException が発生
                Console.WriteLine($"ポート番号を設定しました: {port}");
            }
            catch (FormatException ex)
            {
                // FormatException という低レベルな詳細を、業務・機能単位の例外でラップする
                throw new InvalidOperationException(
                    $"ポート設定「{rawValue}」の読み込みに失敗しました。",
                    innerException: ex);
            }
        }
    }
}