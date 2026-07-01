namespace XARCBackend.DTOs
{
    public class FetchUserRequest
    {
        public string UserId { get; set; } = string.Empty;

        public int ModuleId { get; set; }
    }
}