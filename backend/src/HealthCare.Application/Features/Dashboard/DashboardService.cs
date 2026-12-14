using HealthCare.Application.Common.Interfaces;
using HealthCare.Application.Features.Patients;
using HealthCare.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Application.Features.Dashboard;

public class DashboardService(IAppDbContext db) : IDashboardService
{
    public async Task<DashboardStatsDto> GetStatsAsync(CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-6);
        var patients = db.Patients.AsNoTracking();

        var weekDates = await patients.Where(p => p.CreatedAt >= weekStart).Select(p => p.CreatedAt).ToListAsync(cancellationToken);
        var statuses = await db.PreAuthorizations.AsNoTracking().Select(p => p.Status).ToListAsync(cancellationToken);
        var genders = await patients.Select(p => p.Gender).ToListAsync(cancellationToken);
        var recent = await patients.OrderByDescending(p => p.CreatedAt).Take(5).ToListAsync(cancellationToken);

        return new DashboardStatsDto(
            genders.Count,
            weekDates.Count(d => d >= today),
            weekDates.Count,
            await patients.CountAsync(p => p.Source == RegistrationSource.Ai, cancellationToken),
            Enum.GetValues<PreAuthStatus>().ToDictionary(s => s.ToString(), s => statuses.Count(x => x == s)),
            Enum.GetValues<Gender>().ToDictionary(g => g.ToString(), g => genders.Count(x => x == g)),
            Enumerable.Range(0, 7).Select(i => weekStart.AddDays(i))
                .Select(d => new DailyCount(DateOnly.FromDateTime(d), weekDates.Count(x => x.Date == d))).ToList(),
            recent.Select(PatientDto.From).ToList());
    }
}
