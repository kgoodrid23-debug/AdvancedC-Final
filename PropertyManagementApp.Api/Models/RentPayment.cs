using System.ComponentModel.DataAnnotations.Schema;

public class RentPayment
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int RentScheduleId { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // ACH, Card, Check, Cash
    public string TransactionReference { get; set; } = string.Empty;
    public Tenant Tenant { get; set; } = null!;
    public RentSchedule RentSchedule { get; set; } = null!;
}