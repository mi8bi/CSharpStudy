namespace CSharpStudy
{
    internal class AuditScope : IDisposable
    {
        internal string OperationName { get; private set; }
        private bool _disposed;

        internal AuditScope(string operationName)
        {
            OperationName = operationName;
            _disposed = false;
            Console.WriteLine($"[Audit Start] {operationName}");
        }

        public void Dispose()
        {
            if (_disposed) return;
            Console.WriteLine($"[Audit End] {OperationName}");
            _disposed = true;
        }

        internal void ParseTimeoutSeconds(string rawValue)
        {
            try
            {
                int result = int.Parse(rawValue);
                if (result < 1 || result > 3600)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(rawValue),
                        result,
                        "タイムアウト秒数は 1 以上 3600 以下で指定してください。");
                }
            } catch (FormatException e) {
                throw new InvalidOperationException(
                    $"タイムアウト設定「{rawValue}」の解析に失敗しました。",
                    e);
            }
        }
    }

    internal class ExceptionExercise
    {
        public static void Run()
        {
            using var scope = new AuditScope("LoadTimeout");
            try
            {
                scope.ParseTimeoutSeconds("abc");
            } catch (InvalidOperationException e)
            {
                Console.WriteLine("[ケースA: 捕捉した例外]");
                Console.WriteLine(e);
            }

            Console.WriteLine();

            try
            {
                scope.ParseTimeoutSeconds("-5");
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine("[ケースB: 捕捉した例外]");
                Console.WriteLine(e);
            }
        }
    }
}
