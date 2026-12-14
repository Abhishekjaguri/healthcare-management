using HealthCare.Domain.Enums;

namespace HealthCare.Api.Controllers;

public static class AppRoles
{
    public const string FrontDesk = $"{nameof(UserRole.FrontDesk)},{nameof(UserRole.Admin)}";
}
