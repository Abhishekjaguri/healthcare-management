using HealthCare.Application.Common.Interfaces;
using HealthCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public const string TableSuffix = "_Abhishek_Jaguri";

    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<PreAuthorization> PreAuthorizations => Set<PreAuthorization>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<string>().HaveMaxLength(200);
        builder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
            entity.SetTableName($"{entity.ClrType.Name}{TableSuffix}");
    }
}
