using System.Globalization;
using System.Text.RegularExpressions;
using HealthCare.Application.Common.Exceptions;
using HealthCare.Application.Common.Interfaces;
using HealthCare.Application.Features.Patients;
using HealthCare.Domain.Enums;

namespace HealthCare.Infrastructure.Ai;

public partial class TextPatientExtractor : IPatientExtractor
{
    private static readonly string[] DateFormats = ["yyyy-MM-dd", "dd-MM-yyyy", "dd/MM/yyyy", "d/M/yyyy", "dd MMM yyyy", "d MMM yyyy"];

    public Task<PatientRequest> ExtractAsync(ExtractPatientRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            throw new AppException("Reading images needs an AI key on the server. Paste the patient details as text instead.");
        return Task.FromResult(Extract(request.Text));
    }

    public static PatientRequest Extract(string text)
    {
        var values = text.Split('\n').Select(line => line.Split(':', 2)).Where(parts => parts.Length == 2)
            .GroupBy(parts => Key(parts[0])).ToDictionary(g => g.Key, g => g.First()[1].Trim());

        string? Get(params string[] keys) => keys.Select(k => values.GetValueOrDefault(k)).FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
        string? Match(Regex regex) => regex.Match(text) is { Success: true } m ? m.Value.Trim() : null;

        var names = (Get("name", "fullname", "patientname") ?? string.Empty).Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        return new PatientRequest
        {
            FirstName = Get("firstname") ?? names.ElementAtOrDefault(0),
            LastName = Get("lastname", "surname") ?? names.ElementAtOrDefault(1),
            DateOfBirth = DateOnly.TryParseExact(Get("dob", "dateofbirth", "birthdate"), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dob) ? dob : null,
            Gender = Enum.TryParse<Gender>(Get("gender", "sex"), true, out var gender) ? gender : null,
            Phone = Get("phone", "mobile", "phonenumber", "contact") ?? Match(PhoneRegex()),
            Email = Get("email", "emailaddress") ?? Match(EmailRegex()),
            AddressLine = Get("address", "addressline", "street"),
            City = Get("city"),
            State = Get("state"),
            PostalCode = Get("postalcode", "pincode", "pin", "zip", "zipcode"),
            EmergencyContactName = Get("emergencycontact", "emergencycontactname"),
            EmergencyContactPhone = Get("emergencyphone", "emergencycontactphone")
        };
    }

    private static string Key(string label) => new string(label.Where(char.IsLetter).ToArray()).ToLowerInvariant();

    [GeneratedRegex(@"\+?\d[\d\s-]{8,}\d")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"[\w.+-]+@[\w-]+\.[\w.]+")]
    private static partial Regex EmailRegex();
}
