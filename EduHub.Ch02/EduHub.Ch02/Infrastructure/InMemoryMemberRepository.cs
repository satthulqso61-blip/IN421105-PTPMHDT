using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> _members = [];

    public void Add(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        _members.Add(member);
    }

    public Member? GetById(Guid id) => _members.FirstOrDefault(m => m.Id == id);

    public Member? GetByStudentId(string studentId) =>
        _members.FirstOrDefault(m => string.Equals(m.StudentId, studentId?.Trim(), StringComparison.OrdinalIgnoreCase));

    public IReadOnlyCollection<Member> GetAll() => _members.AsReadOnly();
}
