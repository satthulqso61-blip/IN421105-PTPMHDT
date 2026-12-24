using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Services;

public sealed class ReportService : IReportService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IAppLogger _logger;
    private IReportStrategy _reportStrategy;

    public ReportService(
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        IEventRepository eventRepository,
        IReportStrategy reportStrategy,
        IAppLogger logger)
    {
        _clubRepository = clubRepository ?? throw new ArgumentNullException(nameof(clubRepository));
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _eventRepository = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
        _reportStrategy = reportStrategy ?? throw new ArgumentNullException(nameof(reportStrategy));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void SetStrategy(IReportStrategy strategy)
    {
        _reportStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        _logger.LogInfo($"Đã chuyển chiến lược xuất báo cáo sang {strategy.GetType().Name}.");
    }

    public string GenerateSummaryReport()
    {
        var clubs = _clubRepository.GetAll();
        var members = _memberRepository.GetAll();
        var events = _eventRepository.GetAll();

        _logger.LogInfo($"Đang xuất báo cáo bằng {_reportStrategy.GetType().Name}.");
        return _reportStrategy.Format(clubs, members, events);
    }
}
