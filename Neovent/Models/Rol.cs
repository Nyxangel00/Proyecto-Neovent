using System.ComponentModel.DataAnnotations;

namespace Neovent.Models
{
    // Representa los roles utilizados para controlar el acceso al sistema.
    public class Rol
    {
        [Key]
        public int IdRol { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreRol { get; set; } = string.Empty;
    }
}