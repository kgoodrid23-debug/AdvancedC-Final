public class EvictionTemplate
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty; // late-rent-notice, pay-or-quit-3day, etc.
    public string Title { get; set; } = string.Empty;
    public string BodyText { get; set; } = string.Empty;
}