using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    public LoggingClubRepository(IClubRepository inner, IAppLogger logger)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _logger.LogInfo($"[repo] Add club '{club.Name}' (Id: {club.Id})");
        _inner.Add(club);
    }

    public Club? GetById(Guid id) => _inner.GetById(id);

    public Club? GetByName(string name) => _inner.GetByName(name);

    public IReadOnlyCollection<Club> GetAll() => _inner.GetAll();
}
