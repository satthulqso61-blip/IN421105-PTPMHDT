using System.Text;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Infrastructure;
using EduHub.Ch02.Interfaces;
using EduHub.Ch02.Services;

namespace EduHub.Ch02;

internal static class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== DEMO EDUHUB CH02 - SOLID & 4 DESIGN PATTERNS ===\n");

        // Composition Root: chỉ duy nhất Program.cs khởi tạo các đối tượng cụ thể bằng từ khóa `new`
        IAppLogger logger = new ConsoleLogger();
        IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);
        IMemberRepository memberRepo = new InMemoryMemberRepository();
        IEventRepository eventRepo = new InMemoryEventRepository();

        INotificationServiceFactory notificationFactory = new NotificationServiceFactory();
        INotificationService emailNotifier = notificationFactory.Create(NotificationChannel.Email);
        INotificationService slackNotifier = notificationFactory.Create(NotificationChannel.Slack);

        IReportStrategy consoleStrategy = new ConsoleReportStrategy();
        IReportStrategy csvStrategy = new CsvReportStrategy();

        IClubService clubService = new ClubService(clubRepo, memberRepo, emailNotifier, logger);
        IEventService eventService = new EventService(clubRepo, memberRepo, eventRepo, slackNotifier, logger);
        IReportService reportService = new ReportService(clubRepo, memberRepo, eventRepo, consoleStrategy, logger);

        IEventObserver logObserver = new LogNotifier(logger);
        IEventObserver emailObserver = new EmailNotifier(emailNotifier, "ban-su-kien@eduhub.local");

        // 1. TẠO CLB & THÀNH VIÊN (Decorator Pattern: LoggingClubRepository tự ghi log khi Add)
        Console.WriteLine("=== [1/5] TẠO CLB & THÊM THÀNH VIÊN (DECORATOR) ===");
        var techClub = clubService.CreateClub("CLB Lập trình & AI", "Nghiên cứu phần mềm và AI");
        var mediaClub = clubService.CreateClub("CLB Truyền thông", "Sáng tạo nội dung sinh viên");

        var memberA = clubService.RegisterMemberToClub(
            techClub.Id, "DTH210001", "Nguyễn Văn An", "an.nv@student.edu.vn", "0901234567");
        var memberB = clubService.RegisterMemberToClub(
            techClub.Id, "DTH210002", "Trần Thị Bình", "binh.tt@student.edu.vn", "0912345678");
        clubService.RegisterMemberToClub(
            mediaClub.Id, "DTH210003", "Lê Hoàng Cường", "cuong.lh@student.edu.vn", "0923456789");

        // 2. OBSERVER PATTERN (Subscribe -> CreateEvent -> Unsubscribe -> CreateEvent)
        Console.WriteLine("\n=== [2/5] OBSERVER PATTERN (SUBSCRIBE / UNSUBSCRIBE) ===");
        eventService.Subscribe(logObserver);
        eventService.Subscribe(emailObserver);

        var workshop = eventService.CreateEvent(
            techClub.Id,
            "Workshop SOLID trong thực tế",
            DateTime.Now.AddDays(7),
            "Hội trường A",
            maxParticipants: 60);

        eventService.RegisterMemberForEvent(workshop.Id, memberA.Id);
        eventService.CheckInMember(workshop.Id, memberA.Id);

        logger.LogInfo("Hủy đăng ký EmailNotifier khỏi EventService...");
        eventService.Unsubscribe(emailObserver);

        eventService.CreateEvent(
            mediaClub.Id,
            "Talkshow Kỹ năng Truyền thông",
            DateTime.Now.AddDays(14),
            "Phòng B203",
            maxParticipants: 80);

        // 3. STRATEGY PATTERN (Đổi chiến lược báo cáo Console <-> CSV tại runtime)
        Console.WriteLine("\n=== [3/5] STRATEGY PATTERN (CONSOLE & CSV REPORT) ===");
        Console.WriteLine(reportService.GenerateSummaryReport());

        reportService.SetStrategy(csvStrategy);
        Console.WriteLine("--- BÁO CÁO ĐỊNH DẠNG CSV ---");
        Console.WriteLine(reportService.GenerateSummaryReport());

        // 4. FACTORY PATTERN (Khởi tạo linh hoạt Email / SMS / Slack qua NotificationServiceFactory)
        Console.WriteLine("=== [4/5] FACTORY PATTERN (NOTIFICATION CHANNELS) ===");
        foreach (var channel in Enum.GetValues<NotificationChannel>())
        {
            var sender = notificationFactory.Create(channel);
            sender.Send("student@eduhub.local", "Thông báo thử nghiệm", $"Gửi thành công qua kênh {channel}.");
        }

        // 5. KIỂM TRA LỖI NGHIỆP VỤ (Invariants & Domain Rules)
        Console.WriteLine("\n=== [5/5] KIỂM TRA LỖI NGHIỆP VỤ ===");
        TryExecute("Check-in khi chưa đăng ký sự kiện", () =>
            eventService.CheckInMember(workshop.Id, memberB.Id), logger);

        TryExecute("Tạo CLB tên rỗng", () =>
            clubService.CreateClub("   "), logger);

        var capacityClub = Club.Create("CLB Thể thao", "Rèn luyện thể chất");
        for (int i = 1; i <= Club.DefaultMaxMembers; i++)
            capacityClub.AddMember(Member.Create($"SV{i:D4}", $"Sinh viên {i}", $"sv{i}@student.edu.vn").Id);

        logger.LogInfo($"Đã nạp đủ {capacityClub.MemberIds.Count}/{capacityClub.MaxMembers} thành viên (HasRoom = {capacityClub.HasRoom()}).");
        TryExecute("Thêm thành viên thứ 51 vượt giới hạn Club.HasRoom()", () =>
            capacityClub.AddMember(Member.Create("SV0051", "Sinh viên 51", "sv51@student.edu.vn").Id), logger);

        Console.WriteLine("\n=== DEMO HOÀN TẤT MƯỢT MÀ ===");
    }

    private static void TryExecute(string scenario, Action action, IAppLogger logger)
    {
        try
        {
            action();
            logger.LogError($"[KHÔNG MONG ĐỢI] Kịch bản '{scenario}' lẽ ra phải ném ngoại lệ.");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            logger.LogWarning($"[OK - Đã chặn] {scenario}: {ex.Message}");
        }
    }
}
