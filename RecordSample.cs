namespace CSharpStudy
{
    internal class RecordSample
    {
        public static void Run()
        {
            Console.WriteLine("--- モダンC#: record ---");

            var task1 = new WorkItem(1, "WPF画面の設計", IsDone: false);
            var task2 = new WorkItem(1, "WPF画面の設計", IsDone: false);

            Console.WriteLine($"task1: {task1}");
            Console.WriteLine($"値ベース等価性 (task1 == task2): {task1 == task2}"); // True

            var completedTask = task1 with { IsDone = true };
            Console.WriteLine($"task1 (変更なし): {task1}");
            Console.WriteLine($"completedTask (with式): {completedTask}");
        }

        private sealed record WorkItem(int Id, string Title, bool IsDone);
    }
}
