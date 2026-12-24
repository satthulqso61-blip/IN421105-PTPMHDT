using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Interfaces;

public interface IClubRepository
{
    void Add(Club club);
    Club? GetById(Guid id);
    Club? GetByName(string name);
    IReadOnlyCollection<Club> GetAll();
}
