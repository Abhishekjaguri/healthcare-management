using HealthCare.Application.Common.Interfaces;
using HealthCare.Domain.Entities;
using HealthCare.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HealthCare.Infrastructure.Persistence;

public static class DbInitializer
{
    public const string DemoPassword = "Password@123";

    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        await db.Database.EnsureCreatedAsync();
        await SeedAsync(db, hasher);
    }

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher)
    {
        if (await db.Users.AnyAsync()) return;

        var hash = hasher.Hash(DemoPassword);
        db.Users.AddRange(
            new User { FullName = "Aarav Admin", Email = "admin@carepoint.com", PasswordHash = hash, Role = UserRole.Admin },
            new User { FullName = "Dr. Meera Rao", Email = "doctor@carepoint.com", PasswordHash = hash, Role = UserRole.Doctor },
            new User { FullName = "Rohan Patient", Email = "patient@carepoint.com", PasswordHash = hash, Role = UserRole.Patient },
            new User { FullName = "Priya Sharma", Email = "frontdesk@carepoint.com", PasswordHash = hash, Role = UserRole.FrontDesk });

        db.Patients.AddRange(
            NewPatient("PT-00000001", "Ananya", "Verma", new DateOnly(1992, 4, 18), Gender.Female, "9876543210", "Dehradun", "Uttarakhand", "248001", -3),
            NewPatient("PT-00000002", "Vikram", "Singh", new DateOnly(1978, 11, 2), Gender.Male, "9812345678", "Haridwar", "Uttarakhand", "249401", -1),
            NewPatient("PT-00000003", "Sana", "Qureshi", new DateOnly(2001, 7, 25), Gender.Female, "9898989898", "Rishikesh", "Uttarakhand", "249201", 0));

        await db.SaveChangesAsync();
    }

    private static Patient NewPatient(string code, string first, string last, DateOnly dob, Gender gender, string phone,
        string city, string state, string postal, int daysAgo) => new()
    {
        PatientCode = code, FirstName = first, LastName = last, DateOfBirth = dob, Gender = gender, Phone = phone,
        AddressLine = "12 Rajpur Road", City = city, State = state, PostalCode = postal,
        CreatedAt = DateTime.UtcNow.AddDays(daysAgo)
    };
}
