using XARCBackend.Models;

namespace XARCBackend.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserByUserIdAsync(string userId);

        Task UpdateUserAsync(User user);
    }
}