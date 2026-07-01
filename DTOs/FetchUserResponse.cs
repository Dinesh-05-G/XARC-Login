namespace XARCBackend.DTOs
{
    public class FetchUserResponse
    {
       public bool Success { get; set; }

       public string Message { get; set; } = string.Empty;

       public string UserId { get; set; } = string.Empty;

       public string EmployeeName { get; set; } = string.Empty;

       public string Role { get; set; } = string.Empty;

       public string ModuleName { get; set; } = string.Empty;
    }
}