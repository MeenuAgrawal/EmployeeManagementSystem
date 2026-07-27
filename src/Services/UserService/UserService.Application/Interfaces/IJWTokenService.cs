using UserService.Domain.Entities;

namespace UserService.Application;

public interface IJWTokenService
{
    Task<string> GenerateTokenAsyc(ApplicationUser applicationUser);
}
