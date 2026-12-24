using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Interfaces;

public interface IEventRepository
{
    void Add(Event clubEvent);
    Event? GetById(Guid id);
    IReadOnlyCollection<Event> GetByClubId(Guid clubId);
    IReadOnlyCollection<Event> GetAll();
}
