using NCMS.Core.DTOs.Auth;

namespace NCMS.Core.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}
