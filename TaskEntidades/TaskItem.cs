 
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskEntidades
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        // Requisito: Nombre de la tarea. La validación se aplica aquí (backend) [cite: 50]
        [Required(ErrorMessage = "El título de la tarea es obligatorio.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
         
        public bool IsCompleted { get; set; }

        // Campo para registrar la fecha de creación
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Clave Foránea (Foreign Key) para la relación con el Usuario
        [ForeignKey("User")]
        public int UserId { get; set; }

        // Propiedad de navegación para Entity Framework Core
        public User User { get; set; } = null!;
    }
}