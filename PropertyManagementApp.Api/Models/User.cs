namespace PropertyManagementApp.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // Admin, Landlord, Tenant
        public int? TenantId { get; set; } // only populated if Role == "Tenant"
        public Tenant? Tenant { get; set; }
    }
}