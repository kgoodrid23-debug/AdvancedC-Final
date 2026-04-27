namespace PropertyManagementApp.Shared.DTOs
{
    public class MaintenanceProjectDTO
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public decimal BidAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public string PropertyAddress { get; set; } = string.Empty;
    }
}