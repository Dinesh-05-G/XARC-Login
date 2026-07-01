namespace XARCBackend.Models
{
    public class User
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public int FailedAttempts { get; set; }

        public bool IsLocked { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? LastLogin { get; set; }
    }
}