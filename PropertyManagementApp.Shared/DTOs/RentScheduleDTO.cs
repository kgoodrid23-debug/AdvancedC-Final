namespace PropertyManagementApp.Shared.DTOs
{
    public class RentScheduleDTO
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public int PropertyId { get; set; }
        public decimal BaseRent { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal LateFee { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string PropertyAddress { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
    }
}