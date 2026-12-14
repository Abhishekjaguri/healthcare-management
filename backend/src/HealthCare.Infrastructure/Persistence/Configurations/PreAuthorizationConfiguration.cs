using HealthCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.Infrastructure.Persistence.Configurations;

public class PreAuthorizationConfiguration : IEntityTypeConfiguration<PreAuthorization>
{
    public void Configure(EntityTypeBuilder<PreAuthorization> builder)
    {
        builder.Property(p => p.ReferenceNumber).HasMaxLength(20);
        builder.Property(p => p.Notes).HasMaxLength(1000);
        builder.Property(p => p.DecisionRemarks).HasMaxLength(500);
        builder.HasIndex(p => p.ReferenceNumber).IsUnique();
        builder.HasIndex(p => p.Status);
        builder.HasOne(p => p.Patient).WithMany(p => p.PreAuthorizations).HasForeignKey(p => p.PatientId).OnDelete(DeleteBehavior.Restrict);
    }
}
