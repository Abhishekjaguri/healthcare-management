using System.Security.Claims;
using System.Text;
using HealthCare.Application.Common.Interfaces;
using HealthCare.Infrastructure.Ai;
using HealthCare.Infrastructure.Authentication;
using HealthCare.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace HealthCare.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(o => o.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenService, TokenService>();
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.Configure<AiSettings>(configuration.GetSection("Ai"));

        if (string.IsNullOrWhiteSpace(configuration["Ai:ApiKey"]))
            services.AddScoped<IPatientExtractor, TextPatientExtractor>();
        else
            services.AddHttpClient<IPatientExtractor, GeminiPatientExtractor>();

        var jwt = configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.Zero
        });
        services.AddAuthorization();

        return services;
    }
}
