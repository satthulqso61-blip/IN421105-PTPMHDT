using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = [];

    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _clubs.Add(club);
    }

    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);

    public Club? GetByName(string name) =>
        _clubs.FirstOrDefault(c => string.Equals(c.Name, name?.Trim(), StringComparison.OrdinalIgnoreCase));

    public IReadOnlyCollection<Club> GetAll() => _clubs.AsReadOnly();
}
