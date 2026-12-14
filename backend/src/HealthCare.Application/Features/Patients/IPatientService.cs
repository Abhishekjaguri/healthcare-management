namespace HealthCare.Application.Features.Patients;

public interface IPatientService
{
    Task<List<PatientDto>> GetAllAsync(string? search, CancellationToken cancellationToken);
    Task<PatientDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PatientDto> CreateAsync(PatientRequest request, CancellationToken cancellationToken);
    Task<PatientDto> UpdateAsync(int id, PatientRequest request, CancellationToken cancellationToken);
    Task<PatientRequest> ExtractAsync(ExtractPatientRequest request, CancellationToken cancellationToken);
}
