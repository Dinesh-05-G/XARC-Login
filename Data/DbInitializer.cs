using XARCBackend.Models;

namespace XARCBackend.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Users.Any())
            {
                context.Users.Add(new User
                {
                    UserId = "EMP001",
                    EmployeeName = "John",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    FailedAttempts = 0,
                    IsLocked = false,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    LastLogin = null
                });

                context.SaveChanges();
            }
            if (!context.Modules.Any())
            {
               context.Modules.Add(new Module
               {
                  ModuleName = "MediVR",
                  Version = "1.0.0",
                  ExePath = @"C:\Users\dines\Videos\aws demo.exe",
                  IsActive = true
                });

    context.SaveChanges();
}
        }   
    }
}