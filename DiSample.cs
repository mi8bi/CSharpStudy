using Microsoft.Extensions.DependencyInjection;

namespace CSharpStudy;

public static class DiSample
{
    public static void Run()
    {
        Console.WriteLine("--- Step 3: DI (Microsoft.Extensions.DependencyInjection) ---");

        var services = new ServiceCollection();

        // インターフェースと実装をライフタイム付きで登録
        services.AddSingleton<IClock, SystemClock>();
        services.AddTransient<INotifier, ConsoleNotifier>();
        services.AddTransient<ReportService>();

        using ServiceProvider provider = services.BuildServiceProvider();

        // 1回目の解決
        var report1 = provider.GetRequiredService<ReportService>();
        report1.Generate("月次レポート");

        // 2回目の解決（Singleton は同じインスタンス、Transient は新しいインスタンスになる）
        var report2 = provider.GetRequiredService<ReportService>();
        report2.Generate("週次レポート");
    }

    public interface IClock
    {
        DateTime Now { get; }
        Guid InstanceId { get; }
    }

    private sealed class SystemClock : IClock
    {
        public Guid InstanceId { get; } = Guid.NewGuid();
        public DateTime Now => DateTime.Now;
    }

    public interface INotifier
    {
        void Send(string message);
    }

    private sealed class ConsoleNotifier(IClock clock) : INotifier
    {
        public void Send(string message) =>
            Console.WriteLine($"[{clock.Now:HH:mm:ss} | ClockId:{clock.InstanceId.ToString()[..6]}] {message}");
    }

    private sealed class ReportService(INotifier notifier)
    {
        public void Generate(string title) =>
            notifier.Send($"\"{title}\" を出力しました");
    }
}