namespace PropertyManagementApp.Shared.DTOs
{
    public class WorkLogDTO
    {
        public int Id { get; set; }
        public int MaintenanceProjectId { get; set; }
        public DateTime ClockIn { get; set; }
        public DateTime? ClockOut { get; set; }
        public string GpsLocation { get; set; } = string.Empty;
        public string Materials { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string ProofPhotoUrl { get; set; } = string.Empty;
        public string VendorSignature { get; set; } = string.Empty;
    }
}