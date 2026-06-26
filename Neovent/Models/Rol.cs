using System.ComponentModel.DataAnnotations;

namespace Neovent.Models
{
    public class Rol
    {
        [Key]
        public int IdRol { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreRol { get; set; } = string.Empty;
    }
}