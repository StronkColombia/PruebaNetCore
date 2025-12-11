using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TaskEntidades
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        // NOTA: En un sistema real, guardarías un hash de la contraseña, no el texto plano.
        // Aquí lo llamamos PasswordHash, pero la lógica de hashing debe ir en TaskNegocio/AuthService.
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Propiedad de navegación para Entity Framework Core
        // Esto crea la relación 1-a-Muchos: Un usuario tiene muchas tareas.
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}