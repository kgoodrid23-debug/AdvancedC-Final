
public class Property
{
    public int Id { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public ICollection<Tenant> Tenants { get; set; } = new List<Tenant>();
    public ICollection<MaintenanceProject> MaintenanceProjects { get; set; } = new List<MaintenanceProject>();
}