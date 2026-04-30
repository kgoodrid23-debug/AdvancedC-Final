using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertyManagementApp.Shared.DTOs
{
    public class LoginResponseDTO
    {
        public string Token { get; set; } = "";
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Role { get; set; } = "";
        public int? TenantId { get; set; }
    }
}
