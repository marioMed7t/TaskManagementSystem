using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.DTOs
{
    public class CreateTaskDtO
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }
    }
}
