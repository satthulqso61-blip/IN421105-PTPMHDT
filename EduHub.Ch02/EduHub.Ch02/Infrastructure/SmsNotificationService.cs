using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class SmsNotificationService : INotificationService
{
    public void Send(string recipient, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(recipient))
            throw new ArgumentException("Người nhận SMS không được để trống.", nameof(recipient));

        Console.WriteLine($"[SMS] Tới: {recipient} | [{subject}] {message}");
    }
}
