public class EvictionStep
{
    public int Id { get; set; }
    public int EvictionCaseId { get; set; }
    public string StepName { get; set; } = string.Empty;
    public bool IsComplete { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public EvictionCase EvictionCase { get; set; } = null!;
}