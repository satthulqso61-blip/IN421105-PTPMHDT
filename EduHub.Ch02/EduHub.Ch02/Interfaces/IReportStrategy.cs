using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Interfaces;

public interface IReportStrategy
{
    string Format(
        IReadOnlyCollection<Club> clubs,
        IReadOnlyCollection<Member> members,
        IReadOnlyCollection<Event> events);
}
