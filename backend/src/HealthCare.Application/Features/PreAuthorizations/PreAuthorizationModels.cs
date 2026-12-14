using System.ComponentModel.DataAnnotations;
using HealthCare.Domain.Entities;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.Features.PreAuthorizations;

public class PreAuthorizationRequest
{
    [Required] public int? PatientId { get; init; }
    [Required, StringLength(100)] public string? InsuranceProvider { get; init; }
    [Required, StringLength(50)] public string? PolicyNumber { get; init; }
    [Required, StringLength(20)] public string? DiagnosisCode { get; init; }
    [Required, StringLength(20)] public string? ProcedureCode { get; init; }
    [Required, StringLength(200)] public string? ProcedureDescription { get; init; }
    [Required, StringLength(100)] public string? RequestingDoctor { get; init; }
    [Required] public DateOnly? PlannedDate { get; init; }
    [Required, Range(0, 100000000)] public decimal? EstimatedCost { get; init; }
    [StringLength(1000)] public string? Notes { get; init; }
    public bool Submit { get; init; }
}

public class DecisionRequest
{
    [Required] public bool? Approved { get; init; }
    [StringLength(500)] public string? Remarks { get; init; }
}

public record PreAuthorizationDto(
    int Id,
    string ReferenceNumber,
    int PatientId,
    string PatientName,
    string PatientCode,
    string InsuranceProvider,
    string PolicyNumber,
    string DiagnosisCode,
    string ProcedureCode,
    string ProcedureDescription,
    string RequestingDoctor,
    DateOnly PlannedDate,
    decimal EstimatedCost,
    string? Notes,
    PreAuthStatus Status,
    DateTime? SubmittedAt,
    DateTime? DecidedAt,
    string? DecisionRemarks,
    DateTime CreatedAt)
{
    public static PreAuthorizationDto From(PreAuthorization p) => new(
        p.Id, p.ReferenceNumber, p.PatientId, p.Patient.FullName, p.Patient.PatientCode,
        p.InsuranceProvider, p.PolicyNumber, p.DiagnosisCode, p.ProcedureCode, p.ProcedureDescription,
        p.RequestingDoctor, p.PlannedDate, p.EstimatedCost, p.Notes, p.Status,
        p.SubmittedAt, p.DecidedAt, p.DecisionRemarks, p.CreatedAt);
}
