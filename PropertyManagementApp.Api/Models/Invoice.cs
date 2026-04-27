
using System.ComponentModel.DataAnnotations.Schema;

public class Invoice
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int PropertyId { get; set; }
    public int? MaintenanceProjectId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Draft"; // Draft, Sent, Paid, Overdue
    [Column(TypeName = "decimal(18,2)")]

    public decimal TaxRate { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Tenant Tenant { get; set; } = null!;
    public Property Property { get; set; } = null!;
    public ICollection<InvoiceLineItem> LineItems { get; set; } = new List<InvoiceLineItem>();
}