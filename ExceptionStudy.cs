using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpStudy
{
    internal class ExceptionStudy
    {
        public static void Run()
        {
            Console.WriteLine("==== 例外処理の学習 ====");

            TestBasicTryCatch();
            Console.WriteLine();

            // 2. 複数の catch と具体的な例外の捕捉
            TestMultipleCatch("abc"); // 意図的にFormatExceptionを発生させる
        }

        private static void TestBasicTryCatch()
        {
            Console.WriteLine("--- 1. 基本の try-catch-finally ---");
            int numerator = 10;
            int denominator = 0;

            try
            {
                int result = numerator / denominator; // ここで DivideByZeroException が発生
                Console.WriteLine($"計算結果: {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"[エラー捕捉]: ゼロで割ることはできません。詳細: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("[クリーンアップ]: finallyブロックは常に実行されます。");
            }
        }

        private static void TestMultipleCatch(string inputString)
        {
            Console.WriteLine("--- 2. 複数の catch ブロック ---");
            try
            {
                // 数値に変換できない文字列をパースすると FormatException が発生する
                int number = int.Parse(inputString);
                int result = 100 / number;
                Console.WriteLine($"変換成功: {number}, 計算結果: {result}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"[形式エラー]: 数値に変換できない文字列です -> {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"[ゼロ除算エラー]: {ex.Message}");
            }
            catch (Exception ex)
            {
                // 想定外のすべての例外をキャッチ（必ず一番下に書く）
                Console.WriteLine($"[予期せぬエラー]: {ex.GetType().Name} - {ex.Message}");
            }
        }
    }
}
