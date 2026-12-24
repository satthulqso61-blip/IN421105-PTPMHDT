using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class EmailNotificationService : INotificationService
{
    public void Send(string recipient, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(recipient))
            throw new ArgumentException("Địa chỉ người nhận email không được để trống.", nameof(recipient));

        Console.WriteLine($"[EMAIL] Tới: {recipient} | Tiêu đề: {subject} | Nội dung: {message}");
    }
}
