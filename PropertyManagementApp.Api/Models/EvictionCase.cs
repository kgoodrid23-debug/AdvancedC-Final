
public class EvictionCase
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int PropertyId { get; set; }
    public string Reason { get; set; } = string.Empty; // Late Rent, Lease Violation, Other
    public DateTime CaseOpenDate { get; set; }
    public string Status { get; set; } = "Open"; // Open, Closed, Resolved
    public string AttorneyNotes { get; set; } = string.Empty;
    public Tenant Tenant { get; set; } = null!;
    public Property Property { get; set; } = null!;
    public ICollection<EvictionNotice> Notices { get; set; } = new List<EvictionNotice>();
    public ICollection<EvictionStep> Steps { get; set; } = new List<EvictionStep>();
}