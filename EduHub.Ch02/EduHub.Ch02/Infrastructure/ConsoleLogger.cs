using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class ConsoleLogger : IAppLogger
{
    public void LogInfo(string message) =>
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [INFO] {message}");

    public void LogWarning(string message) =>
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [WARN] {message}");

    public void LogError(string message) =>
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [ERROR] {message}");
}
