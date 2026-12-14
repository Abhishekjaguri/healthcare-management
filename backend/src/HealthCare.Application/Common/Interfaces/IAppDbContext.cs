using HealthCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Patient> Patients { get; }
    DbSet<PreAuthorization> PreAuthorizations { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
