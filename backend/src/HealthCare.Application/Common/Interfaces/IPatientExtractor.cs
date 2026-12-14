using HealthCare.Application.Features.Patients;

namespace HealthCare.Application.Common.Interfaces;

public interface IPatientExtractor
{
    Task<PatientRequest> ExtractAsync(ExtractPatientRequest request, CancellationToken cancellationToken);
}
