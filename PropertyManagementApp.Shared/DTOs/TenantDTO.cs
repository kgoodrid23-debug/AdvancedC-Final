namespace PropertyManagementApp.Shared.DTOs
{
    public class TenantDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int PropertyId { get; set; }
        public string Unit { get; set; } = string.Empty;
    }
}