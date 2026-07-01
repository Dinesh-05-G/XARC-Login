using XARCBackend.DTOs;

namespace XARCBackend.Services
{
    public interface IAuthService
    {
        Task<FetchUserResponse> FetchUserAsync(FetchUserRequest request);

        Task<LoginResponse> LoginAsync(LoginRequest request);
    }
}