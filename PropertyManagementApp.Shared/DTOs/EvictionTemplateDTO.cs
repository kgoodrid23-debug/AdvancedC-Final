namespace PropertyManagementApp.Shared.DTOs
{
    public class EvictionTemplateDTO
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string BodyText { get; set; } = string.Empty;
    }
}