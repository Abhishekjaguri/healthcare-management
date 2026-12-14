using System.ComponentModel.DataAnnotations;
using HealthCare.Domain.Entities;
using HealthCare.Domain.Enums;

namespace HealthCare.Application.Features.Patients;

public class PatientRequest
{
    [Required, StringLength(50)] public string? FirstName { get; init; }
    [Required, StringLength(50)] public string? LastName { get; init; }
    [Required] public DateOnly? DateOfBirth { get; init; }
    [Required] public Gender? Gender { get; init; }
    [Required, Phone, StringLength(20)] public string? Phone { get; init; }
    [EmailAddress, StringLength(100)] public string? Email { get; init; }
    [Required, StringLength(200)] public string? AddressLine { get; init; }
    [Required, StringLength(50)] public string? City { get; init; }
    [Required, StringLength(50)] public string? State { get; init; }
    [Required, StringLength(10)] public string? PostalCode { get; init; }
    [StringLength(100)] public string? EmergencyContactName { get; init; }
    [Phone, StringLength(20)] public string? EmergencyContactPhone { get; init; }
    public RegistrationSource Source { get; init; } = RegistrationSource.Manual;
}

public class ExtractPatientRequest
{
    public string? Text { get; init; }
    public string? ImageBase64 { get; init; }
    public string? ImageMediaType { get; init; }
}

public record PatientDto(
    int Id,
    string PatientCode,
    string FirstName,
    string LastName,
    string FullName,
    DateOnly DateOfBirth,
    int Age,
    Gender Gender,
    string Phone,
    string? Email,
    string AddressLine,
    string City,
    string State,
    string PostalCode,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    RegistrationSource Source,
    DateTime CreatedAt)
{
    public static PatientDto From(Patient p) => new(
        p.Id, p.PatientCode, p.FirstName, p.LastName, p.FullName, p.DateOfBirth, p.Age, p.Gender,
        p.Phone, p.Email, p.AddressLine, p.City, p.State, p.PostalCode,
        p.EmergencyContactName, p.EmergencyContactPhone, p.Source, p.CreatedAt);
}
