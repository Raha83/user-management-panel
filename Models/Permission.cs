namespace ManagementPanel.Models
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public virtual List<Role> Roles { get; set; } = [];
    }
}