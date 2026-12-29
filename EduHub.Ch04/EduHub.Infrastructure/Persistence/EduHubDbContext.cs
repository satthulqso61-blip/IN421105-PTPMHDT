using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(m => m.Id);

            b.Property(m => m.StudentId)
                .HasMaxLength(20)
                .IsRequired();
            b.HasIndex(m => m.StudentId)
                .IsUnique();

            b.Property(m => m.FullName)
                .HasMaxLength(150)
                .IsRequired();

            b.Property(m => m.Email)
                .HasMaxLength(200)
                .IsRequired();
            b.HasIndex(m => m.Email)
                .IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(c => c.Id);

            b.Property(c => c.Name)
                .HasMaxLength(150)
                .IsRequired();

            b.Property(c => c.Description)
                .HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(e => e.Id);

            b.Property(e => e.Name)
                .HasMaxLength(200)
                .IsRequired();

            b.Property(e => e.Description)
                .HasMaxLength(1000);

            b.Property(e => e.Location)
                .HasMaxLength(200);

            b.Property(e => e.Capacity)
                .HasDefaultValue(100);

            b.HasOne<Club>()
                .WithMany()
                .HasForeignKey(e => e.ClubId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.HasKey(r => r.Id);

            b.Property(r => r.Status)
                .HasMaxLength(20)
                .IsRequired();

            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(r => new { r.MemberId, r.EventId })
                .IsUnique();
        });
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
            return;

        var techClub = Club.Create("CLB Lập trình", "Học tập và thực hành kỹ thuật phần mềm");
        var aiClub = Club.Create("CLB AI & Data", "Nghiên cứu trí tuệ nhân tạo và khoa học dữ liệu");
        var designClub = Club.Create("CLB Thiết kế", "Thiết kế UI/UX và sản phẩm sáng tạo");
        Clubs.AddRange(techClub, aiClub, designClub);

        var workshop = Event.Create(
            "Workshop .NET 10",
            techClub.Id,
            DateTime.UtcNow.AddDays(7),
            capacity: 100,
            description: "Làm chủ Clean Architecture, EF Core 10 và REST API.",
            location: "Hội trường A");

        var hackathon = Event.Create(
            "Hackathon nhỏ",
            aiClub.Id,
            DateTime.UtcNow.AddDays(14),
            capacity: 2,
            description: "Sự kiện giới hạn 2 chỗ để kiểm thử nghiệp vụ đầy chỗ.",
            location: "Phòng Lab B203");

        Events.AddRange(workshop, hackathon);

        if (!await Members.AnyAsync(ct))
        {
            var member1 = Member.Create("SV001", "Nguyễn Văn An", "an.nv@eduhub.local");
            var member2 = Member.Create("SV002", "Trần Thị Bình", "binh.tt@eduhub.local");
            var member3 = Member.Create("SV003", "Lê Hoàng Cường", "cuong.lh@eduhub.local");
            Members.AddRange(member1, member2, member3);
        }

        await SaveChangesAsync(ct);
    }
}
