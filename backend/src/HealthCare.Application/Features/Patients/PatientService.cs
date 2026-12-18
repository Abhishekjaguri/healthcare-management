using HealthCare.Application.Common.Exceptions;
using HealthCare.Application.Common.Interfaces;
using HealthCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Application.Features.Patients;

public class PatientService(IAppDbContext db, IPatientExtractor extractor) : IPatientService
{
    public async Task<List<PatientDto>> GetAllAsync(string? search, CancellationToken cancellationToken)
    {
        var query = db.Patients.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.FirstName.Contains(term) || p.LastName.Contains(term)
                || p.PatientCode.Contains(term) || p.Phone.Contains(term));
        }

        var patients = await query.OrderByDescending(p => p.CreatedAt).ToListAsync(cancellationToken);
        return patients.Select(PatientDto.From).ToList();
    }

    public async Task<PatientDto> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        PatientDto.From(await FindAsync(id, cancellationToken));

    public async Task<PatientDto> CreateAsync(PatientRequest request, CancellationToken cancellationToken)
    {
        Validate(request);
        var patient = new Patient { PatientCode = await NewPatientCodeAsync(cancellationToken), Source = request.Source };
        Map(request, patient);

        var isDuplicate = await db.Patients.AnyAsync(p => p.FirstName == patient.FirstName && p.LastName == patient.LastName
            && p.DateOfBirth == patient.DateOfBirth && p.Phone == patient.Phone, cancellationToken);
        if (isDuplicate)
            throw new AppException("A patient with the same name, date of birth and phone is already registered.", 409);

        db.Patients.Add(patient);
        await db.SaveChangesAsync(cancellationToken);
        return PatientDto.From(patient);
    }

    public async Task<PatientDto> UpdateAsync(int id, PatientRequest request, CancellationToken cancellationToken)
    {
        Validate(request);
        var patient = await FindAsync(id, cancellationToken);
        Map(request, patient);
        patient.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return PatientDto.From(patient);
    }

    public Task<PatientRequest> ExtractAsync(ExtractPatientRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Text) && string.IsNullOrWhiteSpace(request.ImageBase64))
            throw new AppException("Add patient details as text or upload an image.");
        return extractor.ExtractAsync(request, cancellationToken);
    }

    private async Task<Patient> FindAsync(int id, CancellationToken cancellationToken) =>
        await db.Patients.FirstOrDefaultAsync(p => p.Id == id, cancellationToken) ?? throw new NotFoundException("Patient", id);

    private async Task<string> NewPatientCodeAsync(CancellationToken cancellationToken)
    {
        string code;
        do code = $"PT-{Guid.NewGuid():N}"[..11].ToUpperInvariant();
        while (await db.Patients.AnyAsync(p => p.PatientCode == code, cancellationToken));
        return code;
    }

    private static void Validate(PatientRequest request)
    {
        if (request.DateOfBirth > DateOnly.FromDateTime(DateTime.Today))
            throw new AppException("Date of birth cannot be in the future.");
    }

    private static void Map(PatientRequest request, Patient patient)
    {
        patient.FirstName = request.FirstName!.Trim();
        patient.LastName = request.LastName!.Trim();
        patient.DateOfBirth = request.DateOfBirth!.Value;
        patient.Gender = request.Gender!.Value;
        patient.Phone = request.Phone!.Trim();
        patient.Email = request.Email?.Trim().ToLowerInvariant();
        patient.AddressLine = request.AddressLine!.Trim();
        patient.City = request.City!.Trim();
        patient.State = request.State!.Trim();
        patient.PostalCode = request.PostalCode!.Trim();
        patient.EmergencyContactName = request.EmergencyContactName?.Trim();
        patient.EmergencyContactPhone = request.EmergencyContactPhone?.Trim();
    }
}
