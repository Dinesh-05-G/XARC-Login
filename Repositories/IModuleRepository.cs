using XARCBackend.Models;

namespace XARCBackend.Repositories
{
    public interface IModuleRepository
    {
        Task<Module?> GetModuleByIdAsync(int moduleId);

        Task UpdateModuleAsync(Module module);
    }
}