using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class SlackNotificationService : INotificationService
{
    public void Send(string recipient, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(recipient))
            throw new ArgumentException("Kênh/người nhận Slack không được để trống.", nameof(recipient));

        Console.WriteLine($"[SLACK] #{recipient} | *{subject}* — {message}");
    }
}
