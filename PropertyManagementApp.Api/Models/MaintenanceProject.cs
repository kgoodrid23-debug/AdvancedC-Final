
using System.ComponentModel.DataAnnotations.Schema;

public class MaintenanceProject
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = "Bid"; // Bid, Approved, Work Order, Invoiced, Closed
    public string VendorName { get; set; } = string.Empty;
    [Column(TypeName = "decimal(18,2)")]
    public decimal BidAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public Property Property { get; set; } = null!;
    public ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
}