namespace EduHub.Ch02.Domain;

public sealed class Club
{
    public const int DefaultMaxMembers = 50;

    private readonly List<Guid> _memberIds = [];

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public int MaxMembers { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<Guid> MemberIds => _memberIds.AsReadOnly();

    private Club(Guid id, string name, string description, int maxMembers, DateTime createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        MaxMembers = maxMembers;
        CreatedAt = createdAt;
    }

    public static Club Create(string name, string description = "", int maxMembers = DefaultMaxMembers)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên CLB không được để trống.", nameof(name));

        if (maxMembers <= 0 || maxMembers > DefaultMaxMembers)
            throw new ArgumentException(
                $"Số lượng thành viên tối đa phải nằm trong khoảng từ 1 đến {DefaultMaxMembers}.",
                nameof(maxMembers));

        return new Club(
            Guid.NewGuid(),
            name.Trim(),
            description?.Trim() ?? string.Empty,
            maxMembers,
            DateTime.Now);
    }

    public bool HasRoom() => _memberIds.Count < MaxMembers;

    public bool ContainsMember(Guid memberId) => _memberIds.Contains(memberId);

    public void AddMember(Guid memberId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("Mã thành viên không hợp lệ.", nameof(memberId));

        if (_memberIds.Contains(memberId))
            throw new InvalidOperationException("Thành viên đã thuộc CLB này.");

        if (!HasRoom())
            throw new InvalidOperationException($"CLB '{Name}' đã đạt giới hạn {MaxMembers} thành viên.");

        _memberIds.Add(memberId);
    }
}
