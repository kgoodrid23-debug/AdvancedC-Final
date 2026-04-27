public class CommunicationLog
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Type { get; set; } = string.Empty; // SMS, Email, Call
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public string SentBy { get; set; } = string.Empty;
    public Tenant Tenant { get; set; } = null!;
}