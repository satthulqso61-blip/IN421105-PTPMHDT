using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Services;

public sealed class EventService : IEventService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IEventRepository _eventRepository;
    private readonly INotificationService _notificationService;
    private readonly IAppLogger _logger;
    private readonly List<IEventObserver> _observers = [];

    public EventService(
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        IEventRepository eventRepository,
        INotificationService notificationService,
        IAppLogger logger)
    {
        _clubRepository = clubRepository ?? throw new ArgumentNullException(nameof(clubRepository));
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _eventRepository = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Subscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Remove(observer);
    }

    public Event CreateEvent(
        Guid clubId,
        string title,
        DateTime eventDate,
        string location = "",
        int maxParticipants = 100)
    {
        var club = _clubRepository.GetById(clubId)
            ?? throw new InvalidOperationException("Không tìm thấy CLB tổ chức sự kiện.");

        var clubEvent = Event.Create(club.Id, title, eventDate, location, maxParticipants);
        _eventRepository.Add(clubEvent);
        _logger.LogInfo($"Đã tạo sự kiện '{clubEvent.Title}' cho CLB '{club.Name}' vào {clubEvent.EventDate:dd/MM/yyyy HH:mm}.");

        foreach (var observer in _observers.ToList())
            observer.OnEventCreated(clubEvent, club);

        return clubEvent;
    }

    public void RegisterMemberForEvent(Guid eventId, Guid memberId)
    {
        var clubEvent = _eventRepository.GetById(eventId)
            ?? throw new InvalidOperationException("Không tìm thấy sự kiện.");

        var member = _memberRepository.GetById(memberId)
            ?? throw new InvalidOperationException("Không tìm thấy thành viên.");

        clubEvent.Register(member.Id);
        _logger.LogInfo($"Thành viên {member.StudentId} đã đăng ký sự kiện '{clubEvent.Title}'.");
        _notificationService.Send(
            member.Email,
            "Xác nhận đăng ký sự kiện",
            $"Bạn đã đăng ký thành công sự kiện '{clubEvent.Title}' ngày {clubEvent.EventDate:dd/MM/yyyy}.");
    }

    public void CheckInMember(Guid eventId, Guid memberId)
    {
        var clubEvent = _eventRepository.GetById(eventId)
            ?? throw new InvalidOperationException("Không tìm thấy sự kiện.");

        var member = _memberRepository.GetById(memberId)
            ?? throw new InvalidOperationException("Không tìm thấy thành viên.");

        clubEvent.CheckIn(member.Id);
        _logger.LogInfo($"Điểm danh thành công: {member.StudentId} - '{clubEvent.Title}'.");
    }

    public IReadOnlyCollection<Event> GetEventsByClub(Guid clubId) =>
        _eventRepository.GetByClubId(clubId);
}
