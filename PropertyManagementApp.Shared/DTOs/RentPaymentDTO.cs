namespace PropertyManagementApp.Shared.DTOs
{
    public class RentPaymentDTO
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public int RentScheduleId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string TransactionReference { get; set; } = string.Empty;
    }
}