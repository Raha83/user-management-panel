using Microsoft.AspNetCore.Identity;

namespace ManagementPanel.Models
{
    public class Role : IdentityRole
    {
        public string? Description { get; set; }
        public virtual List<Permission> Permissions { get; set; } = [];
    }
}