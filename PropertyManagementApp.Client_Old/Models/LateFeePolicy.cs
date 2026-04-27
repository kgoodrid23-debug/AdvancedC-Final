public class LateFeePolicy
{
    public int Id { get; set; }
    public int GracePeriodDays { get; set; } = 3;
    public string FeeType { get; set; } = "Flat"; // Flat, Percentage
    public decimal FeeValue { get; set; }
    public bool PerDayAccrual { get; set; }
}