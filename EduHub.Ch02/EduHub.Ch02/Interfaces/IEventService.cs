using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Interfaces;

public interface IEventService
{
    Event CreateEvent(Guid clubId, string title, DateTime eventDate, string location = "", int maxParticipants = 100);
    void RegisterMemberForEvent(Guid eventId, Guid memberId);
    void CheckInMember(Guid eventId, Guid memberId);
    IReadOnlyCollection<Event> GetEventsByClub(Guid clubId);
}
