public class RentSchedule
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int PropertyId { get; set; }
    public decimal BaseRent { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Unpaid"; // Paid, Unpaid, Partial, Late
    public decimal LateFee { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public Property Property { get; set; } = null!;
}