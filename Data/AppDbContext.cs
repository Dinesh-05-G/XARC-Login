using Microsoft.EntityFrameworkCore;
using XARCBackend.Models;

namespace XARCBackend.Data
{
    public class AppDbContext : DbContext
    {
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Module> Modules { get; set; }

    public DbSet<LoginAttempt> LoginAttempts { get; set; }

    public DbSet<AuditLog> AuditLogs { get; set; }
    }
}