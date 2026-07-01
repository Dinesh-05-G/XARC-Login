namespace XARCBackend.DTOs
{
    public class LoginRequest
    {
        public string UserId { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public int ModuleId { get; set; }
    }
}