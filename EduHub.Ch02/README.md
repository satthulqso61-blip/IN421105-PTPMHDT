# BÀI TẬP CHƯƠNG 2 — PHÂN TÍCH VI PHẠM SOLID TRONG `ClubManager`

## 1. Bối cảnh

Trong bài tập **EduHub Chương 2** (quản lý **Câu lạc bộ - CLB**, **Thành viên**, **Sự kiện**), mã nguồn ban đầu thường được viết theo hướng thủ tục dồn vào một lớp trung tâm dạng **God class** mang tên `ClubManager`. Lớp này gánh cùng lúc toàn bộ trách nhiệm từ kiểm tra dữ liệu đầu vào, lưu trữ danh sách trong bộ nhớ, ghi file log trực tiếp, rẽ nhánh `if/else` để gửi thông báo qua Gmail/Yahoo, cho đến định dạng và in báo cáo ra màn hình.

> **Lưu ý:** Trong repository hiện tại, thư mục `EduHub.Ch01/` chỉ chứa các thực thể mô hình miền của Chương 1 (`Adviser`, `Sponsor`, `SponsorshipContract`, `FundManager`, `FundReport`). Do đó, đoạn mã `ClubManager` dưới đây là **mã nguồn minh họa lớp God class cũ theo kịch bản đề bài Chương 2** dùng làm cơ sở phân tích, đánh số dòng và lập bảng đối chiếu hướng refactor cho nhánh `feature/solid-refactor`.

---

## 2. Mã nguồn minh họa God class `ClubManager` cũ

```csharp
// Minh họa lớp God class ClubManager cũ (đánh số dòng phục vụ bảng đối chiếu)
01: public class ClubManager
02: {
03:     private readonly List<Club> _clubs = new();
04:     private readonly List<Member> _members = new();
05:     private readonly List<ClubEvent> _events = new();
06:
07:     public void RegisterClub(Club club, string notifyProvider)
08:     {
09:         // 1. Kiểm tra dữ liệu (Validation)
10:         if (string.IsNullOrWhiteSpace(club.Name))
11:             throw new ArgumentException("Tên CLB không được để trống!");
12:         if (club.MaxMembers <= 0)
13:             throw new ArgumentException("Số lượng thành viên tối đa phải > 0!");
14:
15:         // 2. Lưu trữ dữ liệu trực tiếp vào List trong bộ nhớ
16:         _clubs.Add(club);
17:
18:         // 3. Ghi log trực tiếp ra hệ thống file
19:         File.AppendAllText("eduhub.log", $"[{DateTime.Now}] Tạo CLB: {club.Name}\n");
20:
21:         // 4. Rẽ nhánh cứng để gửi thông báo Gmail / Yahoo
22:         if (notifyProvider == "Gmail")
23:             Console.WriteLine($"[Gmail SMTP] Đã gửi mail xác nhận CLB {club.Name}");
24:         else if (notifyProvider == "Yahoo")
25:             Console.WriteLine($"[Yahoo SMTP] Đã gửi mail xác nhận CLB {club.Name}");
26:         else
27:             throw new NotSupportedException($"Không hỗ trợ nhà cung cấp: {notifyProvider}");
28:     }
29:
30:     public void AddMember(Guid clubId, Member member, string notifyProvider)
31:     {
32:         if (string.IsNullOrWhiteSpace(member.StudentId) || !member.Email.Contains("@"))
33:             throw new ArgumentException("Thông tin thành viên không hợp lệ!");
34:         var club = _clubs.FirstOrDefault(c => c.Id == clubId)
35:             ?? throw new InvalidOperationException("Không tìm thấy CLB!");
36:         _members.Add(member);
37:         File.AppendAllText("eduhub.log", $"[{DateTime.Now}] Thêm SV {member.StudentId} vào {club.Name}\n");
38:         if (notifyProvider == "Gmail")
39:             Console.WriteLine($"[Gmail SMTP] Chào mừng {member.FullName}");
40:         else if (notifyProvider == "Yahoo")
41:             Console.WriteLine($"[Yahoo SMTP] Chào mừng {member.FullName}");
42:     }
43:
44:     public void CreateEvent(Guid clubId, ClubEvent ev)
45:     {
46:         if (string.IsNullOrWhiteSpace(ev.Title) || ev.EventDate < DateTime.Now)
47:             throw new ArgumentException("Thông tin sự kiện không hợp lệ!");
48:         _events.Add(ev);
49:         File.AppendAllText("eduhub.log", $"[{DateTime.Now}] Tạo sự kiện: {ev.Title}\n");
50:     }
51:
52:     // 5. Trộn lẫn định dạng và in báo cáo trực tiếp ra Console
53:     public void PrintReport()
54:     {
55:         Console.WriteLine("=== BÁO CÁO TỔNG HỢP EDUHUB ===");
56:         Console.WriteLine($"Tổng số CLB: {_clubs.Count}");
57:         Console.WriteLine($"Tổng số thành viên: {_members.Count}");
58:         Console.WriteLine($"Tổng số sự kiện: {_events.Count}");
59:         foreach (var club in _clubs)
60:             Console.WriteLine($"- {club.Name} (tối đa {club.MaxMembers} thành viên)");
61:     }
62: }
```

Ngoài ra, khi thiết kế mở rộng theo hướng đối tượng sơ khai từ `ClubManager`, hệ thống còn dễ xuất hiện một interface "phình to" (fat interface) hoặc kế thừa sai hợp đồng như ví dụ dưới đây:

```csharp
// Minh họa vi phạm LSP/ISP khi gom mọi hành vi vào một interface duy nhất
63: public interface IClubOperations
64: {
65:     void RegisterClub(Club club);
66:     void AddMember(Guid clubId, Member member);
67:     void CreateEvent(Guid clubId, ClubEvent ev);
68:     void SendEmail(string to, string message);
69:     void WriteLog(string message);
70:     void PrintReport();
71: }
72:
73: // Ví dụ lớp khách/chỉ đọc hoặc kênh SMS không hỗ trợ đủ hành vi
74: public class ReadOnlyReportViewer : IClubOperations
75: {
76:     public void RegisterClub(Club club) => throw new NotSupportedException();
77:     public void AddMember(Guid clubId, Member member) => throw new NotSupportedException();
78:     public void CreateEvent(Guid clubId, ClubEvent ev) => throw new NotSupportedException();
79:     public void SendEmail(string to, string message) => throw new NotSupportedException();
80:     public void WriteLog(string message) => throw new NotSupportedException();
81:     public void PrintReport() => Console.WriteLine("Hiển thị báo cáo...");
82: }
```

---

## 3. Phân tích chi tiết 4 nhóm vi phạm SOLID

### 3.1. Vi phạm SRP (Single Responsibility Principle — Đơn trách nhiệm)

- **Nguyên lý:** Một lớp chỉ nên có **một lý do duy nhất để thay đổi**, tương ứng với một trách nhiệm rõ ràng.
- **Biểu hiện trong `ClubManager` (dòng 01–62):**
  1. **Kiểm tra hợp lệ dữ liệu (Validation):** tự kiểm tra tên CLB, số lượng thành viên tối đa, MSSV/email, ngày tổ chức sự kiện (dòng 10–13, 32–33, 46–47).
  2. **Lưu trữ dữ liệu (Persistence):** trực tiếp nắm giữ và thao tác trên 3 `List<T>` (`_clubs`, `_members`, `_events`) (dòng 03–05, 16, 36, 48).
  3. **Ghi nhật ký (Logging):** tự định dạng timestamp và gọi `File.AppendAllText("eduhub.log", ...)` (dòng 19, 37, 49).
  4. **Gửi thông báo (Notification):** xử lý logic gửi email qua Gmail/Yahoo ngay trong luồng nghiệp vụ đăng ký CLB và thêm thành viên (dòng 22–27, 38–41).
  5. **Định dạng và in báo cáo (Reporting / Presentation):** gom số liệu và gọi `Console.WriteLine` trực tiếp để xuất báo cáo (dòng 53–61).
- **Hậu quả:**
  - Chỉ cần thay đổi 1 trong 5 yêu cầu (ví dụ: đổi quy tắc kiểm tra email, đổi format log, đổi định dạng báo cáo từ Console sang CSV/JSON, đổi nơi lưu từ `List` sang SQL/JSON) đều phải mở và sửa cùng một lớp `ClubManager`.
  - Lớp phình to nhanh khi thêm nghiệp vụ mới của Chương 2 (duyệt sự kiện, điểm danh, thu quỹ...), dễ gây lỗi hồi quy (regression bug) ở các chức năng không liên quan.
  - Không thể tái sử dụng riêng lẻ từng phần (ví dụ: tái sử dụng logic báo cáo hoặc ghi log ở module khác).

### 3.2. Vi phạm OCP (Open/Closed Principle — Đóng với sửa đổi, mở với mở rộng)

- **Nguyên lý:** Các thành phần phần mềm nên **mở cho việc mở rộng** (thêm hành vi mới) nhưng **đóng cho việc sửa đổi** (không phải sửa mã nguồn ổn định đã có).
- **Biểu hiện trong `ClubManager`:**
  - **Rẽ nhánh cứng `if / else if` theo chuỗi `notifyProvider`** ở cả `RegisterClub` (dòng 22–27) lẫn `AddMember` (dòng 38–41) để phân biệt `"Gmail"` và `"Yahoo"`.
  - **Định dạng báo cáo cố định** trong `PrintReport()` (dòng 53–61): muốn thêm xuất Markdown, JSON, CSV hoặc báo cáo riêng theo từng CLB đều buộc phải sửa thân hàm cũ hoặc thêm nhánh `if/else`.
- **Hậu quả:**
  - Khi nhà trường yêu cầu thêm kênh thông báo mới (Outlook, SMS, Zalo, Telegram, email nội bộ `@school.edu.vn`), lập trình viên phải sửa trực tiếp ở nhiều phương thức trong `ClubManager` (dễ bỏ sót giữa `RegisterClub` và `AddMember`).
  - Mỗi lần sửa tăng nguy cơ làm hỏng các kênh cũ (`Gmail`, `Yahoo`) và bắt buộc phải kiểm thử lại toàn bộ lớp.
  - So sánh chuỗi thủ công (`"Gmail"`, `"Yahoo"`) dễ phát sinh lỗi chính tả tại runtime (`"gmail"` sẽ rơi vào nhánh `NotSupportedException`).

### 3.3. Vi phạm LSP / ISP (Liskov Substitution Principle / Interface Segregation Principle)

- **Nguyên lý:**
  - **LSP (Thay thế Liskov):** Các lớp con/lớp cài đặt phải có thể thay thế hoàn toàn lớp cha/interface mà không phá vỡ hành vi mong đợi (không ném ngoại lệ bất ngờ như `NotSupportedException`, không thu hẹp hợp đồng).
  - **ISP (Phân tách giao diện):** Không nên ép client phụ thuộc vào những phương thức mà nó không sử dụng; ưu tiên nhiều interface nhỏ, chuyên biệt thay vì một "fat interface".
- **Biểu hiện trong thiết kế cũ:**
  - **Vi phạm LSP (dòng 26–27, 74–82):**
    - Trong `ClubManager.RegisterClub`, nhánh `else` ném `NotSupportedException` cho nhà cung cấp thông báo chưa hỗ trợ; hoặc nếu tạo các lớp kế thừa/cài đặt từ hợp đồng chung nhưng một lớp (như `ReadOnlyReportViewer`) chỉ dùng báo cáo lại phải `throw new NotSupportedException()` ở các hàm ghi dữ liệu/gửi mail — không thể thay thế an toàn cho `IClubOperations` tại nơi gọi.
    - Tương tự, `ClubEvent` hoặc `Member` nếu dùng kế thừa ép buộc (ví dụ: sự kiện trực tuyến nhưng bắt buộc triển khai thuộc tính/hành vi đặt phòng vật lý, hoặc kênh thông báo nội bộ/SMS nhưng bắt buộc cài `SendEmail`).
  - **Vi phạm ISP (dòng 63–71):**
    - Giao diện `IClubOperations` gom tất cả thao tác: quản lý CLB, quản lý thành viên, quản lý sự kiện, gửi email, ghi log, in báo cáo vào cùng một hợp đồng.
    - Một module chỉ cần xem báo cáo (`ReadOnlyReportViewer`), hoặc chỉ cần quản lý sự kiện, vẫn bị ép phụ thuộc và cài đặt cả 6 phương thức dư thừa.
- **Hậu quả:**
  - Mã nguồn đầy các hàm rỗng hoặc `throw new NotSupportedException()`, làm sai lệch hành vi tại thời điểm chạy (runtime crash).
  - Tăng độ kết dính không cần thiết: thay đổi chữ ký của `SendEmail` buộc cả lớp báo cáo phải biên dịch lại và chỉnh sửa.

### 3.4. Vi phạm DIP (Dependency Inversion Principle — Đảo ngược sự phụ thuộc)

- **Nguyên lý:** Module cấp cao (logic nghiệp vụ) không được phụ thuộc trực tiếp vào module cấp thấp (hạ tầng chi tiết như file, Console, SMTP). Cả hai phải phụ thuộc vào **abstraction** (interface).
- **Biểu hiện trong `ClubManager`:**
  - **Phụ thuộc cứng vào `File.AppendAllText("eduhub.log", ...)`** (dòng 19, 37, 49): nghiệp vụ quản lý CLB gắn chặt vào hệ thống tệp cục bộ và đường dẫn hard-code `"eduhub.log"`.
  - **Phụ thuộc cứng vào `List<T>`** (dòng 03–05): khởi tạo trực tiếp `new()` bên trong lớp nghiệp vụ thay vì nhận qua repository abstraction.
  - **Phụ thuộc cứng vào `Console.WriteLine`** (dòng 23, 25, 39, 41, 55–60): vừa giả lập gửi mail vừa in báo cáo trực tiếp ra Console, không thể thay thế bằng hạ tầng thực tế (SMTP, SendGrid, file HTML/CSV, logger có cấu trúc).
- **Hậu quả:**
  - **Gần như không thể viết unit test cô lập:** mỗi lần test `RegisterClub` hay `AddMember` đều sinh tác dụng phụ (side effect) tạo/ghi file `eduhub.log` thật trên ổ đĩa và in rác ra Console.
  - Không thể hoán đổi hạ tầng linh hoạt theo môi trường (ví dụ: môi trường Dev ghi Console/In-memory, Production dùng SQL Server + Serilog + SMTP thực) nếu không sửa code `ClubManager`.
  - Không tận dụng được cơ chế **Dependency Injection (DI)** để quản lý vòng đời đối tượng và kiểm thử bằng Mock/Stub/Fake.

---

## 4. Bảng đối chiếu chi tiết và hướng refactor

| STT | Dòng / Phần vi phạm trong mã cũ | Nguyên lý vi phạm | Hậu quả | Hướng refactor đề xuất |
| :-: | :--- | :--- | :--- | :--- |
| 1 | Toàn lớp `ClubManager` (dòng 01–62): gộp chung validation, lưu trữ, log, thông báo, báo cáo | **SRP** | Một lớp có quá nhiều lý do để thay đổi; phình to, khó đọc, khó bảo trì và dễ gây lỗi dây chuyền khi sửa một tính năng | Tách thành các thành phần đơn trách nhiệm: **Domain Entities** (`Club`, `Member`, `ClubEvent`), **Validators**, **Repositories**, **Services** (`ClubService`, `MemberService`, `EventService`), **Logger**, **Notifier**, **ReportGenerator** |
| 2 | Dòng 10–13, 32–33, 46–47: kiểm tra dữ liệu đầu vào rải rác trong `RegisterClub`, `AddMember`, `CreateEvent` | **SRP** | Trùng lặp logic kiểm tra; khó tái sử dụng quy tắc nghiệp vụ (invariants) ở chỗ khác | Đưa các bất biến (invariant) về chính factory method của Entity (theo phong cách `Create(...)` ở `EduHub.Ch01`) hoặc tách `IValidator<T>` / lớp validator chuyên biệt |
| 3 | Dòng 03–05, 16, 36, 48: tự khởi tạo và thao tác `List<Club>`, `List<Member>`, `List<ClubEvent>` | **SRP**, **DIP** | Nghiệp vụ gắn chặt với cơ chế lưu trữ in-memory; không thể chuyển sang JSON/SQLite/EF Core mà không sửa service | Định nghĩa các interface nhỏ (`IClubRepository`, `IMemberRepository`, `IEventRepository`) và cài đặt `InMemory*Repository` (hoặc `Json*Repository`) tiêm qua constructor |
| 4 | Dòng 19, 37, 49: gọi trực tiếp `File.AppendAllText("eduhub.log", ...)` | **SRP**, **DIP** | Hard-code đường dẫn file; gây side effect khi chạy unit test; khó đổi đích ghi log (Console, File, Serilog) | Tạo interface `IAppLogger` (chỉ có `LogInfo`, `LogWarning`, `LogError`); cài đặt `FileLogger`, `ConsoleLogger` hoặc `NullLogger` (cho test) và tiêm qua constructor |
| 5 | Dòng 22–27, 38–41: `if/else` theo chuỗi `"Gmail"` / `"Yahoo"` trong `RegisterClub` và `AddMember` | **OCP**, **SRP** | Thêm nhà cung cấp mới phải sửa nhiều hàm; dễ lỗi chính tả runtime; phá vỡ code ổn định khi mở rộng | Áp dụng **Strategy Pattern** qua interface `INotificationSender` (`Send(recipient, subject, body)`) với các lớp độc lập `GmailNotifier`, `YahooNotifier`, (mở rộng sau: `OutlookNotifier`, `SmsNotifier`) |
| 6 | Dòng 26–27: nhánh `else` ném `NotSupportedException` khi không khớp tên provider | **OCP**, **LSP** | Hợp đồng hành vi không an toàn, dễ crash runtime khi thêm cấu hình mới | Dùng `INotificationSender` kết hợp registry/DI resolver kiểm tra rõ ràng lúc cấu hình hoặc lớp `NoOpNotifier`/thông báo lỗi cấu hình rõ nghĩa ở composition root |
| 7 | Dòng 53–61: `PrintReport()` vừa tổng hợp số liệu vừa gọi `Console.WriteLine` | **SRP**, **OCP**, **DIP** | Không thể tái sử dụng dữ liệu báo cáo để xuất sang định dạng khác (Markdown, CSV, JSON) hoặc kiểm thử đầu ra tự động | Tách dữ liệu (`ClubSummaryReport`) khỏi định dạng/xuất: tạo `IReportGenerator` / `IReportFormatter` (`ConsoleReportFormatter`, `MarkdownReportFormatter`...) và tiêm nguồn xuất hoặc trả về `string` |
| 8 | Dòng 63–71: fat interface `IClubOperations` gom đủ 6 nhóm hành vi | **ISP** | Mọi lớp cài đặt bị ép phụ thuộc và triển khai các phương thức không cần dùng; tăng coupling khi biên dịch | Chia nhỏ thành các interface chuyên biệt theo vai trò: `IClubRepository`, `IMemberRepository`, `IEventRepository`, `INotificationSender`, `IAppLogger`, `IReportFormatter` |
| 9 | Dòng 74–82: `ReadOnlyReportViewer` ném `NotSupportedException` cho 5/6 phương thức của `IClubOperations` | **LSP**, **ISP** | Vi phạm hợp đồng thay thế: nơi gọi `IClubOperations` có thể bị crash bất ngờ khi nhận `ReadOnlyReportViewer` | `ReadOnlyReportViewer` chỉ triển khai duy nhất interface hẹp cần thiết (ví dụ `IReportViewer` / `IReportFormatter`) — không bao giờ ép triển khai thao tác ghi hay gửi email |

---

## 5. Định hướng kiến trúc sau khi refactor (`EduHub.Ch02`)

```mermaid
flowchart TD
    Program["Program.cs (Composition Root)"]
    ClubSvc["ClubService"]
    MemberSvc["MemberService"]
    EventSvc["EventService"]
    ReportSvc["ReportService"]

    IClubRepo["IClubRepository"]
    IMemberRepo["IMemberRepository"]
    IEventRepo["IEventRepository"]
    INotify["INotificationSender"]
    ILog["IAppLogger"]
    IFormat["IReportFormatter"]

    InMemRepo["InMemory Repositories"]
    Notifiers["GmailNotifier / YahooNotifier / ..."]
    Loggers["FileLogger / ConsoleLogger"]
    Formatters["ConsoleReportFormatter / ..."]

    Program --> ClubSvc
    Program --> MemberSvc
    Program --> EventSvc
    Program --> ReportSvc

    ClubSvc --> IClubRepo
    ClubSvc --> INotify
    ClubSvc --> ILog

    MemberSvc --> IClubRepo
    MemberSvc --> IMemberRepo
    MemberSvc --> INotify
    MemberSvc --> ILog

    EventSvc --> IClubRepo
    EventSvc --> IEventRepo
    EventSvc --> ILog

    ReportSvc --> IClubRepo
    ReportSvc --> IMemberRepo
    ReportSvc --> IEventRepo
    ReportSvc --> IFormat

    IClubRepo -. triển khai .-> InMemRepo
    IMemberRepo -. triển khai .-> InMemRepo
    IEventRepo -. triển khai .-> InMemRepo
    INotify -. triển khai .-> Notifiers
    ILog -. triển khai .-> Loggers
    IFormat -. triển khai .-> Formatters
```

### Tóm tắt lợi ích đạt được sau refactor
1. **SRP:** Mỗi lớp có đúng 1 lý do để thay đổi, dễ đọc, dễ phân công nhóm.
2. **OCP:** Thêm kênh thông báo mới hoặc định dạng báo cáo mới chỉ cần tạo lớp mới cài interface, **không sửa** `ClubService` / `MemberService`.
3. **LSP & ISP:** Các interface nhỏ gọn, đúng vai trò; mọi lớp cài đặt đều thay thế hoàn toàn lẫn nhau mà không ném `NotSupportedException`.
4. **DIP:** Nghiệp vụ phụ thuộc hoàn toàn vào abstraction; có thể kiểm thử đơn vị (unit test) bằng fake/in-memory mà không đụng tới ổ đĩa hay Console.
