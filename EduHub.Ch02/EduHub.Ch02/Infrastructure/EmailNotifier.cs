using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class EmailNotifier : IEventObserver
{
    private readonly INotificationService _notificationService;
    private readonly string _recipient;

    public EmailNotifier(INotificationService notificationService, string recipient = "all-members@eduhub.local")
    {
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        if (string.IsNullOrWhiteSpace(recipient))
            throw new ArgumentException("Địa chỉ người nhận email không được để trống.", nameof(recipient));

        _recipient = recipient.Trim();
    }

    public void OnEventCreated(Event ev, Club club)
    {
        ArgumentNullException.ThrowIfNull(ev);
        ArgumentNullException.ThrowIfNull(club);
        _notificationService.Send(
            _recipient,
            $"[Sự kiện mới] {ev.Title}",
            $"CLB '{club.Name}' vừa mở đăng ký sự kiện '{ev.Title}' ngày {ev.EventDate:dd/MM/yyyy HH:mm} tại {ev.Location}.");
    }
}
