using System.Text;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class ConsoleReportStrategy : IReportStrategy
{
    public string Format(
        IReadOnlyCollection<Club> clubs,
        IReadOnlyCollection<Member> members,
        IReadOnlyCollection<Event> events)
    {
        var builder = new StringBuilder();
        builder.AppendLine("=== BÁO CÁO TỔNG HỢP HỆ THỐNG EDUHUB (CONSOLE) ===");
        builder.AppendLine($"Tổng số CLB: {clubs.Count}");
        builder.AppendLine($"Tổng số thành viên: {members.Count}");
        builder.AppendLine($"Tổng số sự kiện: {events.Count}");
        builder.AppendLine();
        builder.AppendLine("--- Chi tiết CLB ---");
        foreach (var club in clubs)
        {
            var status = club.HasRoom() ? "Còn chỗ" : "Đã đầy";
            builder.AppendLine($"- {club.Name}: {club.MemberIds.Count}/{club.MaxMembers} thành viên ({status})");

            foreach (var ev in events.Where(e => e.ClubId == club.Id))
            {
                builder.AppendLine(
                    $"  * Sự kiện '{ev.Title}' ({ev.EventDate:dd/MM/yyyy}): " +
                    $"Đăng ký {ev.RegisteredMemberIds.Count}/{ev.MaxParticipants}, " +
                    $"Check-in {ev.CheckedInMemberIds.Count}");
            }
        }

        return builder.ToString();
    }
}
