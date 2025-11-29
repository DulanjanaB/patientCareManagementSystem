using Clinic.Application.DTOs.Auth;

namespace Clinic.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<UserDto> RegisterAsync(RegisterRequest request);
        Task<LoginResponse> RefreshTokenAsync(string refreshToken);
        string GenerateJwtToken(Guid userId, string username, List<string> roles);
    }
}
