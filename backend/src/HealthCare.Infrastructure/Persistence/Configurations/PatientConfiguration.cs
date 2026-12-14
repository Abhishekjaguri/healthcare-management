using HealthCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.Infrastructure.Persistence.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.Property(p => p.PatientCode).HasMaxLength(20);
        builder.Property(p => p.Phone).HasMaxLength(20);
        builder.HasIndex(p => p.PatientCode).IsUnique();
        builder.HasIndex(p => new { p.LastName, p.FirstName });
    }
}
