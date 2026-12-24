using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;

    public LogNotifier(IAppLogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void OnEventCreated(Event ev, Club club)
    {
        ArgumentNullException.ThrowIfNull(ev);
        ArgumentNullException.ThrowIfNull(club);
        _logger.LogInfo($"[Observer:Log] Sự kiện mới '{ev.Title}' của CLB '{club.Name}' ngày {ev.EventDate:dd/MM/yyyy HH:mm}.");
    }
}
