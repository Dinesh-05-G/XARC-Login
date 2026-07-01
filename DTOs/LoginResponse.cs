namespace XARCBackend.DTOs
{
    public class LoginResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public int RemainingAttempts { get; set; }

        public bool IsLocked { get; set; }

        public string Token { get; set; } = string.Empty;

        public string ModuleName { get; set; } = string.Empty;

        public string ExePath { get; set; } = string.Empty;
    }
}