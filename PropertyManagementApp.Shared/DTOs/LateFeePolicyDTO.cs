namespace PropertyManagementApp.Shared.DTOs
{
    public class LateFeePoilcyDTO
    {
        public int Id { get; set; }
        public int GracePeriodDays { get; set; }
        public string FeeType { get; set; } = string.Empty;
        public decimal FeeValue { get; set; }
        public bool PerDayAccrual { get; set; }
    }
}