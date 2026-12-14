using HealthCare.Domain.Common;
using HealthCare.Domain.Enums;

namespace HealthCare.Domain.Entities;

public class PreAuthorization : BaseEntity
{
    public string ReferenceNumber { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public string InsuranceProvider { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public string DiagnosisCode { get; set; } = string.Empty;
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureDescription { get; set; } = string.Empty;
    public string RequestingDoctor { get; set; } = string.Empty;
    public DateOnly PlannedDate { get; set; }
    public decimal EstimatedCost { get; set; }
    public string? Notes { get; set; }
    public PreAuthStatus Status { get; private set; } = PreAuthStatus.Draft;
    public DateTime? SubmittedAt { get; private set; }
    public DateTime? DecidedAt { get; private set; }
    public string? DecisionRemarks { get; private set; }

    public void EnsureEditable()
    {
        if (Status != PreAuthStatus.Draft)
            throw new DomainException("Only draft requests can be changed.");
    }

    public void Submit()
    {
        EnsureEditable();
        Status = PreAuthStatus.Submitted;
        SubmittedAt = DateTime.UtcNow;
    }

    public void Decide(bool approved, string? remarks)
    {
        if (Status != PreAuthStatus.Submitted)
            throw new DomainException("Only submitted requests can be approved or denied.");
        Status = approved ? PreAuthStatus.Approved : PreAuthStatus.Denied;
        DecidedAt = DateTime.UtcNow;
        DecisionRemarks = remarks;
    }
}
