using System.ComponentModel.DataAnnotations;

namespace TaskEntidades
{
    public class TaskCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
    }
}