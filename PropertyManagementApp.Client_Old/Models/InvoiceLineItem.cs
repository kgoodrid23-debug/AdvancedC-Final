public class InvoiceLineItem
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // Labor, Material
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public Invoice Invoice { get; set; } = null!;
}