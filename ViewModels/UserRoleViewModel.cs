namespace ManagementPanel.ViewModels
{
    public class UserRoleViewModel
    {
        public string Email { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public IList<string> Roles { get; set; } = null!;
    }
}