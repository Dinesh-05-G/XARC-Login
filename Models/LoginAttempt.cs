namespace XARCBackend.Models
{
    public class LoginAttempt
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public DateTime AttemptTime { get; set; }

        public bool IsSuccessful { get; set; }
    }
}