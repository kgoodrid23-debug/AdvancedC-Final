namespace PropertyManagementApp.Shared.DTOs
{
    public class EvictionCaseDTO
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public int PropertyId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime CaseOpenDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string AttorneyNotes { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public string PropertyAddress { get; set; } = string.Empty;
        public List<EvictionStepDTO> Steps { get; set; } = new();
        public List<EvictionNoticeDTO> Notices { get; set; } = new();
    }
}