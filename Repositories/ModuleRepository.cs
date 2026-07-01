using Microsoft.EntityFrameworkCore;
using XARCBackend.Data;
using XARCBackend.Models;

namespace XARCBackend.Repositories
{
    public class ModuleRepository : IModuleRepository
    {
        private readonly AppDbContext _context;

        public ModuleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Module?> GetModuleByIdAsync(int moduleId)
        {
            return await _context.Modules
                .FirstOrDefaultAsync(m => m.Id == moduleId);
        }

        public async Task UpdateModuleAsync(Module module)
        {
            _context.Modules.Update(module);
            await _context.SaveChangesAsync();
        }
    }
}