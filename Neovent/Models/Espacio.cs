using System.ComponentModel.DataAnnotations;

namespace Neovent.Models
{
    public class Espacio
    {
        [Key]
        public int IdEspacio { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreEspacio { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TipoEspacio { get; set; } = string.Empty;

        public int Capacidad { get; set; }

        [StringLength(255)]
        public string? Descripcion { get; set; }

        public bool Estado { get; set; }
    }
}