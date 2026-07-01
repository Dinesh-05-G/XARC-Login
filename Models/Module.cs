namespace XARCBackend.Models
{
    public class Module
    {
        public int Id { get; set; }

        public string ModuleName { get; set; } = string.Empty;

        public string Version { get; set; } = string.Empty;

        public string ExePath { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}