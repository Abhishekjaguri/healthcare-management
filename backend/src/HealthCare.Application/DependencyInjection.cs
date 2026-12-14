using HealthCare.Application.Features.Auth;
using HealthCare.Application.Features.Dashboard;
using HealthCare.Application.Features.Patients;
using HealthCare.Application.Features.PreAuthorizations;
using Microsoft.Extensions.DependencyInjection;

namespace HealthCare.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) => services
        .AddScoped<IAuthService, AuthService>()
        .AddScoped<IPatientService, PatientService>()
        .AddScoped<IPreAuthorizationService, PreAuthorizationService>()
        .AddScoped<IDashboardService, DashboardService>();
}
