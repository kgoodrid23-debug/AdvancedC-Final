namespace PropertyManagementApp.Shared.DTOs
{
    public class CommunicationLogDTO
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }
        public string SentBy { get; set; } = string.Empty;
    }
}