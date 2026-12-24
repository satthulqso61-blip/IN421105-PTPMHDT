using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Interfaces;

public interface IMemberRepository
{
    void Add(Member member);
    Member? GetById(Guid id);
    Member? GetByStudentId(string studentId);
    IReadOnlyCollection<Member> GetAll();
}
