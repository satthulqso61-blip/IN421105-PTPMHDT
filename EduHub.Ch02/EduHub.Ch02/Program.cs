using System.Text;
using EduHub.Ch02.Infrastructure;
using EduHub.Ch02.Interfaces;
using EduHub.Ch02.Services;

namespace EduHub.Ch02;

internal static class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== DEMO EDUHUB CH02 - KIẾN TRÚC SOLID & DIP ===\n");

        // Composition Root: nối dependency với Decorator Pattern và Factory Pattern
        IAppLogger logger = new ConsoleLogger();
        IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);
        IMemberRepository memberRepo = new InMemoryMemberRepository();
        IEventRepository eventRepo = new InMemoryEventRepository();

        INotificationServiceFactory notificationFactory = new NotificationServiceFactory();
        INotificationService emailNotifier = notificationFactory.Create(NotificationChannel.Email);
        INotificationService smsNotifier = notificationFactory.Create(NotificationChannel.Sms);
        INotificationService slackNotifier = notificationFactory.Create(NotificationChannel.Slack);

        IClubService clubServiceWithEmail = new ClubService(clubRepo, memberRepo, emailNotifier, logger);
        IClubService clubServiceWithSms = new ClubService(clubRepo, memberRepo, smsNotifier, logger);
        IEventService eventService = new EventService(clubRepo, memberRepo, eventRepo, slackNotifier, logger);
        IReportService reportService = new ReportService(clubRepo, memberRepo, eventRepo, logger);

        // 1. Tạo CLB và thêm thành viên (minh họa OCP/LSP: thay thế kênh thông báo không sửa ClubService)
        var techClub = clubServiceWithEmail.CreateClub("CLB Lập trình & AI", "Nghiên cứu phần mềm và AI");
        var mediaClub = clubServiceWithSms.CreateClub("CLB Truyền thông", "Sáng tạo nội dung sinh viên");

        var memberA = clubServiceWithEmail.RegisterMemberToClub(
            techClub.Id, "DTH210001", "Nguyễn Văn An", "an.nv@student.edu.vn", "0901234567");
        var memberB = clubServiceWithSms.RegisterMemberToClub(
            techClub.Id, "DTH210002", "Trần Thị Bình", "binh.tt@student.edu.vn", "0912345678");
        clubServiceWithSms.RegisterMemberToClub(
            mediaClub.Id, "DTH210003", "Lê Hoàng Cường", "cuong.lh@student.edu.vn", "0923456789");

        // 2. Tạo sự kiện, đăng ký và điểm danh
        var workshop = eventService.CreateEvent(
            techClub.Id,
            "Workshop SOLID trong thực tế",
            DateTime.Now.AddDays(7),
            "Hội trường A",
            maxParticipants: 60);

        eventService.RegisterMemberForEvent(workshop.Id, memberA.Id);
        eventService.CheckInMember(workshop.Id, memberA.Id);

        // 3. Kiểm tra nghiệp vụ lỗi Check-in khi chưa đăng ký
        Console.WriteLine("\n--- KIỂM TRA NGHIỆP VỤ CHECK-IN KHI CHƯA ĐĂNG KÝ ---");
        try
        {
            eventService.CheckInMember(workshop.Id, memberB.Id);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning($"Bị từ chối đúng quy tắc nghiệp vụ: {ex.Message}");
        }

        // 4. Kiểm tra giới hạn 50 thành viên của Club.HasRoom()
        Console.WriteLine("\n--- KIỂM TRA GIỚI HẠN 50 THÀNH VIÊN ---");
        var fullClub = clubServiceWithEmail.CreateClub("CLB Thể thao", "Rèn luyện thể chất");
        for (int i = 1; i <= 50; i++)
        {
            clubServiceWithEmail.RegisterMemberToClub(
                fullClub.Id,
                $"SV{i:D4}",
                $"Sinh viên {i}",
                $"sv{i}@student.edu.vn");
        }
        try
        {
            clubServiceWithEmail.RegisterMemberToClub(
                fullClub.Id,
                "SV0051",
                "Sinh viên 51",
                "sv51@student.edu.vn");
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning($"Chặn vượt sĩ số thành công: {ex.Message}");
        }

        // 5. Xuất báo cáo tổng hợp
        Console.WriteLine();
        Console.WriteLine(reportService.GenerateSummaryReport());
    }
}
