public class EvictionNotice
{
    public int Id { get; set; }
    public int EvictionCaseId { get; set; }
    public string NoticeType { get; set; } = string.Empty;
    public string NoticeText { get; set; } = string.Empty;
    public string DeliveryMethod { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public EvictionCase EvictionCase { get; set; } = null!;
}