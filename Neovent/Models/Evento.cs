using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Neovent.Models
{
    public class Evento
    {
        [Key]
        public int IdEvento { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreEvento { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Descripcion { get; set; }

        public DateTime Fecha { get; set; }

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFin { get; set; }

        public int CupoMaximo { get; set; }

        public int IdEspacio { get; set; }

        public int IdEstadoEvento { get; set; }

        [ForeignKey("IdEspacio")]
        public Espacio? Espacio { get; set; }
    }
}
