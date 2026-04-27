namespace PropertyManagementApp.Shared.DTOs
{
    public class InvoiceDTO
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public int PropertyId { get; set; }
        public int? MaintenanceProjectId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TaxRate { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public string PropertyAddress { get; set; } = string.Empty;
        public List<InvoiceLineItemDTO> LineItems { get; set; } = new();
    }
}