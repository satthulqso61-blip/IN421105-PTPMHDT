using System.Text;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Infrastructure;

public sealed class CsvReportStrategy : IReportStrategy
{
    public string Format(
        IReadOnlyCollection<Club> clubs,
        IReadOnlyCollection<Member> members,
        IReadOnlyCollection<Event> events)
    {
        var builder = new StringBuilder();
        builder.AppendLine("ClubName,Members,MaxMembers,Status,EventCount,RegisteredTotal,CheckedInTotal");

        foreach (var club in clubs)
        {
            var clubEvents = events.Where(e => e.ClubId == club.Id).ToList();
            var status = club.HasRoom() ? "Open" : "Full";
            var registeredTotal = clubEvents.Sum(e => e.RegisteredMemberIds.Count);
            var checkedInTotal = clubEvents.Sum(e => e.CheckedInMemberIds.Count);

            builder.AppendLine(
                $"{EscapeCsv(club.Name)},{club.MemberIds.Count},{club.MaxMembers},{status}," +
                $"{clubEvents.Count},{registeredTotal},{checkedInTotal}");
        }

        builder.AppendLine($"#SUMMARY,Clubs={clubs.Count},Members={members.Count},Events={events.Count}");
        return builder.ToString();
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";

        return value;
    }
}
