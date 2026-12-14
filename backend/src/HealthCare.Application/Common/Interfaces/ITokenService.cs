using HealthCare.Domain.Entities;

namespace HealthCare.Application.Common.Interfaces;

public interface ITokenService
{
    string CreateToken(User user);
}
