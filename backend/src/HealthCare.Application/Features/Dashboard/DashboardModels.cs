using HealthCare.Application.Features.Patients;

namespace HealthCare.Application.Features.Dashboard;

public record DailyCount(DateOnly Date, int Count);

public record DashboardStatsDto(
    int TotalPatients,
    int RegisteredToday,
    int RegisteredThisWeek,
    int AiRegistrations,
    Dictionary<string, int> PreAuthorizationsByStatus,
    Dictionary<string, int> GenderSplit,
    List<DailyCount> LastSevenDays,
    List<PatientDto> RecentPatients);
