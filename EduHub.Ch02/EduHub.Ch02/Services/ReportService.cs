using System.Text;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Services;

public sealed class ReportService : IReportService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IAppLogger _logger;

    public ReportService(
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        IEventRepository eventRepository,
        IAppLogger logger)
    {
        _clubRepository = clubRepository ?? throw new ArgumentNullException(nameof(clubRepository));
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _eventRepository = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public string GenerateSummaryReport()
    {
        var clubs = _clubRepository.GetAll();
        var members = _memberRepository.GetAll();
        var events = _eventRepository.GetAll();

        var builder = new StringBuilder();
        builder.AppendLine("=== BÁO CÁO TỔNG HỢP HỆ THỐNG EDUHUB (CH02) ===");
        builder.AppendLine($"Tổng số CLB: {clubs.Count}");
        builder.AppendLine($"Tổng số thành viên: {members.Count}");
        builder.AppendLine($"Tổng số sự kiện: {events.Count}");
        builder.AppendLine();
        builder.AppendLine("--- Chi tiết CLB ---");
        foreach (var club in clubs)
        {
            var status = club.HasRoom() ? "Còn chỗ" : "Đã đầy";
            builder.AppendLine($"- {club.Name}: {club.MemberIds.Count}/{club.MaxMembers} thành viên ({status})");

            var clubEvents = _eventRepository.GetByClubId(club.Id);
            foreach (var ev in clubEvents)
            {
                builder.AppendLine(
                    $"  * Sự kiện '{ev.Title}' ({ev.EventDate:dd/MM/yyyy}): " +
                    $"Đăng ký {ev.RegisteredMemberIds.Count}/{ev.MaxParticipants}, " +
                    $"Check-in {ev.CheckedInMemberIds.Count}");
            }
        }

        _logger.LogInfo("Đã tạo báo cáo tổng hợp EduHub.");
        return builder.ToString();
    }
}
