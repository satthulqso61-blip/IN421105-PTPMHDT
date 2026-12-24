using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Interfaces;

public interface IClubService
{
    Club CreateClub(string name, string description = "", int maxMembers = Club.DefaultMaxMembers);
    Member RegisterMemberToClub(Guid clubId, string studentId, string fullName, string email, string phoneNumber = "");
    IReadOnlyCollection<Club> GetAllClubs();
}
