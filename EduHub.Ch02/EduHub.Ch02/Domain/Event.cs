namespace EduHub.Ch02.Domain;

public sealed class Event
{
    private readonly List<Guid> _registeredMemberIds = [];
    private readonly List<Guid> _checkedInMemberIds = [];

    public Guid Id { get; private set; }
    public Guid ClubId { get; private set; }
    public string Title { get; private set; }
    public DateTime EventDate { get; private set; }
    public string Location { get; private set; }
    public int MaxParticipants { get; private set; }
    public IReadOnlyCollection<Guid> RegisteredMemberIds => _registeredMemberIds.AsReadOnly();
    public IReadOnlyCollection<Guid> CheckedInMemberIds => _checkedInMemberIds.AsReadOnly();

    private Event(
        Guid id,
        Guid clubId,
        string title,
        DateTime eventDate,
        string location,
        int maxParticipants)
    {
        Id = id;
        ClubId = clubId;
        Title = title;
        EventDate = eventDate;
        Location = location;
        MaxParticipants = maxParticipants;
    }

    public static Event Create(
        Guid clubId,
        string title,
        DateTime eventDate,
        string location = "",
        int maxParticipants = 100)
    {
        if (clubId == Guid.Empty)
            throw new ArgumentException("Mã CLB không hợp lệ.", nameof(clubId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Tên sự kiện không được để trống.", nameof(title));

        if (eventDate <= DateTime.Now)
            throw new ArgumentException("Thời gian tổ chức sự kiện phải ở tương lai.", nameof(eventDate));

        if (maxParticipants <= 0)
            throw new ArgumentException("Số lượng người tham gia tối đa phải lớn hơn 0.", nameof(maxParticipants));

        return new Event(
            Guid.NewGuid(),
            clubId,
            title.Trim(),
            eventDate,
            location?.Trim() ?? string.Empty,
            maxParticipants);
    }

    public bool HasCapacity() => _registeredMemberIds.Count < MaxParticipants;

    public bool IsRegistered(Guid memberId) => _registeredMemberIds.Contains(memberId);

    public bool IsCheckedIn(Guid memberId) => _checkedInMemberIds.Contains(memberId);

    public void Register(Guid memberId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("Mã thành viên không hợp lệ.", nameof(memberId));

        if (_registeredMemberIds.Contains(memberId))
            throw new InvalidOperationException("Thành viên đã đăng ký sự kiện này trước đó.");

        if (!HasCapacity())
            throw new InvalidOperationException($"Sự kiện '{Title}' đã đủ {MaxParticipants} người đăng ký.");

        _registeredMemberIds.Add(memberId);
    }

    public void CheckIn(Guid memberId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("Mã thành viên không hợp lệ.", nameof(memberId));

        if (!_registeredMemberIds.Contains(memberId))
            throw new InvalidOperationException($"Thành viên chưa đăng ký sự kiện '{Title}', không thể điểm danh.");

        if (_checkedInMemberIds.Contains(memberId))
            throw new InvalidOperationException("Thành viên đã điểm danh sự kiện này trước đó.");

        _checkedInMemberIds.Add(memberId);
    }
}
