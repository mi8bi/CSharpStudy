namespace CSharpStudy
{
    internal class TaskItem(string Title, int Priority, bool IsDone)
    {
        public string Title { get; } = Title;
        public int Priority { get; } = Priority;
        public bool IsDone { get; } = IsDone;

        public void FilterAndAct(IEnumerable<TaskItem> tasks, Func<TaskItem, bool> predicate, Action<TaskItem> action)
        {
            foreach (var task in tasks)
            {
                if (!predicate(task))
                {
                    continue;
                }

                action(task);
            }
        }

        internal static void Run()
        {
            var tasks = new List<TaskItem>
            {
                new TaskItem("牛乳を買う", Priority: 2, IsDone: false),
                new TaskItem("請求書を送る", Priority: 5, IsDone: false),
                new TaskItem("掃除する", Priority: 1, IsDone: true)
            };

            Action<TaskItem> onMatched = t => Console.WriteLine($"[対象] {t.Title} (優先度: {t.Priority})");
            onMatched += t => Console.WriteLine($"       -> 通知キューに追加しました: {t.Title}");

            tasks[0].FilterAndAct(
                tasks,
                predicate: t => !t.IsDone && t.Priority >= 3,
                action: onMatched
            );
        }
    }
}
