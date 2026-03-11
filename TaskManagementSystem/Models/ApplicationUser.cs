using Microsoft.AspNetCore.Identity;

namespace TaskManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string? ResetCode { get; set; }

        public DateTime? ResetCodeExpiration { get; set; }
        public List<TaskItem>? Employees { get; set; }
    }
}
