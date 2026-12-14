using HealthCare.Application.Common.Exceptions;
using HealthCare.Application.Common.Interfaces;
using HealthCare.Domain.Entities;
using HealthCare.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Application.Features.PreAuthorizations;

public class PreAuthorizationService(IAppDbContext db) : IPreAuthorizationService
{
    public async Task<List<PreAuthorizationDto>> GetAllAsync(PreAuthStatus? status, CancellationToken cancellationToken)
    {
        var items = await db.PreAuthorizations.AsNoTracking().Include(p => p.Patient)
            .Where(p => status == null || p.Status == status)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
        return items.Select(PreAuthorizationDto.From).ToList();
    }

    public async Task<PreAuthorizationDto> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        PreAuthorizationDto.From(await FindAsync(id, cancellationToken));

    public async Task<PreAuthorizationDto> CreateAsync(PreAuthorizationRequest request, CancellationToken cancellationToken)
    {
        var item = new PreAuthorization { ReferenceNumber = $"PA-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid():N}"[..16].ToUpperInvariant() };
        await ApplyAsync(request, item, cancellationToken);
        db.PreAuthorizations.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(item.Id, cancellationToken);
    }

    public async Task<PreAuthorizationDto> UpdateAsync(int id, PreAuthorizationRequest request, CancellationToken cancellationToken)
    {
        var item = await FindAsync(id, cancellationToken);
        item.EnsureEditable();
        await ApplyAsync(request, item, cancellationToken);
        item.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<PreAuthorizationDto> DecideAsync(int id, DecisionRequest request, CancellationToken cancellationToken)
    {
        var item = await FindAsync(id, cancellationToken);
        item.Decide(request.Approved!.Value, request.Remarks?.Trim());
        item.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return PreAuthorizationDto.From(item);
    }

    private async Task<PreAuthorization> FindAsync(int id, CancellationToken cancellationToken) =>
        await db.PreAuthorizations.Include(p => p.Patient).FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
        ?? throw new NotFoundException("Pre-authorization", id);

    private async Task ApplyAsync(PreAuthorizationRequest request, PreAuthorization item, CancellationToken cancellationToken)
    {
        if (!await db.Patients.AnyAsync(p => p.Id == request.PatientId, cancellationToken))
            throw new NotFoundException("Patient", request.PatientId!);
        if (request.PlannedDate < DateOnly.FromDateTime(DateTime.Today))
            throw new AppException("Planned date cannot be in the past.");

        item.PatientId = request.PatientId!.Value;
        item.InsuranceProvider = request.InsuranceProvider!.Trim();
        item.PolicyNumber = request.PolicyNumber!.Trim();
        item.DiagnosisCode = request.DiagnosisCode!.Trim().ToUpperInvariant();
        item.ProcedureCode = request.ProcedureCode!.Trim().ToUpperInvariant();
        item.ProcedureDescription = request.ProcedureDescription!.Trim();
        item.RequestingDoctor = request.RequestingDoctor!.Trim();
        item.PlannedDate = request.PlannedDate!.Value;
        item.EstimatedCost = request.EstimatedCost!.Value;
        item.Notes = request.Notes?.Trim();

        if (request.Submit) item.Submit();
    }
}
