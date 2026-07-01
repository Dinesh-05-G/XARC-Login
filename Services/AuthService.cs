using XARCBackend.DTOs;
using XARCBackend.Repositories;

namespace XARCBackend.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IModuleRepository _moduleRepository;

        public AuthService(
            IUserRepository userRepository,
            IModuleRepository moduleRepository)
        {
            _userRepository = userRepository;
            _moduleRepository = moduleRepository;
        }

        public async Task<FetchUserResponse> FetchUserAsync(FetchUserRequest request)
        {
            var user = await _userRepository.GetUserByUserIdAsync(request.UserId);

            if (user == null)
            {
                return new FetchUserResponse
                {
                    Success = false,
                    Message = "User not found."
                };
            }

            return new FetchUserResponse
            {
                Success = true,
                Message = "User found.",
                UserId = user.UserId,
                EmployeeName = user.EmployeeName,
                Role = user.Role,
                ModuleName = "Human Anatomy VR"
            };
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetUserByUserIdAsync(request.UserId);

            if (user == null)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "User not found."
                };
            }

            if (user.IsLocked)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Account is locked.",
                    IsLocked = true
                };
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash);

            if (!isPasswordValid)
            {
                user.FailedAttempts++;

                if (user.FailedAttempts >= 3)
                {
                    user.IsLocked = true;
                }

                await _userRepository.UpdateUserAsync(user);

                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid password.",
                    RemainingAttempts = 3 - user.FailedAttempts,
                    IsLocked = user.IsLocked
                };
            }

            user.FailedAttempts = 0;
            await _userRepository.UpdateUserAsync(user);

            var module = await _moduleRepository.GetModuleByIdAsync(request.ModuleId);

            if (module == null)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Module not found."
                };
            }

            if (!module.IsActive)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Module is inactive."
                };
            }

            return new LoginResponse
            {
                Success = true,
                Message = "Login successful.",
                RemainingAttempts = 3,
                IsLocked = false,
                Token = string.Empty,
                ModuleName = module.ModuleName,
                ExePath = module.ExePath
            };
        }
    }
}