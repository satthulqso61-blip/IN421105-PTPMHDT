namespace EduHub.Ch02.Interfaces;

public interface IReportService
{
    void SetStrategy(IReportStrategy strategy);
    string GenerateSummaryReport();
}
