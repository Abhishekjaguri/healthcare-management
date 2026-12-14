using HealthCare.Application.Common.Exceptions;
using HealthCare.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Application.Features.Auth;

public class AuthService(IAppDbContext db, IPasswordHasher hasher, ITokenService tokens) : IAuthService
{
    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user is null || !hasher.Verify(request.Password, user.PasswordHash))
            throw new AppException("Invalid email or password.", 401);

        return new AuthResponse(tokens.CreateToken(user), user.FullName, user.Email, user.Role.ToString());
    }
}
