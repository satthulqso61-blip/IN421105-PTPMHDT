using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Services;

public sealed class ClubService : IClubService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly INotificationService _notificationService;
    private readonly IAppLogger _logger;

    public ClubService(
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        INotificationService notificationService,
        IAppLogger logger)
    {
        _clubRepository = clubRepository ?? throw new ArgumentNullException(nameof(clubRepository));
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Club CreateClub(string name, string description = "", int maxMembers = Club.DefaultMaxMembers)
    {
        if (_clubRepository.GetByName(name) is not null)
            throw new InvalidOperationException($"CLB '{name.Trim()}' đã tồn tại trong hệ thống.");

        var club = Club.Create(name, description, maxMembers);
        _clubRepository.Add(club);
        _logger.LogInfo($"Đã tạo CLB '{club.Name}' (giới hạn {club.MaxMembers} thành viên).");
        _notificationService.Send(
            "ban-chu-nhiem@eduhub.local",
            "Thành lập CLB mới",
            $"CLB '{club.Name}' đã được đăng ký thành công.");

        return club;
    }

    public Member RegisterMemberToClub(
        Guid clubId,
        string studentId,
        string fullName,
        string email,
        string phoneNumber = "")
    {
        var club = _clubRepository.GetById(clubId)
            ?? throw new InvalidOperationException("Không tìm thấy CLB được yêu cầu.");

        if (!club.HasRoom())
            throw new InvalidOperationException($"CLB '{club.Name}' đã đủ {club.MaxMembers} thành viên.");

        var member = _memberRepository.GetByStudentId(studentId);
        if (member is null)
        {
            member = Member.Create(studentId, fullName, email, phoneNumber);
            _memberRepository.Add(member);
        }

        club.AddMember(member.Id);
        _logger.LogInfo($"Đã thêm thành viên {member.StudentId} ({member.FullName}) vào CLB '{club.Name}'.");
        _notificationService.Send(
            member.Email,
            $"Chào mừng đến với {club.Name}",
            $"Xin chào {member.FullName}, bạn đã trở thành thành viên chính thức của CLB '{club.Name}'.");

        return member;
    }

    public IReadOnlyCollection<Club> GetAllClubs() => _clubRepository.GetAll();
}
