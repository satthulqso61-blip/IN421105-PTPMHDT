using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _events = [];

    public void Add(Event clubEvent)
    {
        ArgumentNullException.ThrowIfNull(clubEvent);
        _events.Add(clubEvent);
    }

    public Event? GetById(Guid id) => _events.FirstOrDefault(e => e.Id == id);

    public IReadOnlyCollection<Event> GetByClubId(Guid clubId) =>
        _events.Where(e => e.ClubId == clubId).ToList().AsReadOnly();

    public IReadOnlyCollection<Event> GetAll() => _events.AsReadOnly();
}
