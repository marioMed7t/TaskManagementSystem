using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.DTOs
{
    public class ForgetPasswordDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
