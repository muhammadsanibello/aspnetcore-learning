using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.DTOs
{
    public class CreateProjectDto
    {
        [StringLength(100)]
        [Required]
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
