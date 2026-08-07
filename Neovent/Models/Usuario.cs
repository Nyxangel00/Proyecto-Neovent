using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Neovent.Models
{
    // Representa a los usuarios registrados en el sistema.
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Contrasena { get; set; } = string.Empty;

        public int IdRol { get; set; }

        public bool Estado { get; set; }

        public DateTime FechaRegistro { get; set; }

        // Relación con el rol asignado al usuario.
        [ForeignKey("IdRol")]
        public Rol? Rol { get; set; }
    }
}