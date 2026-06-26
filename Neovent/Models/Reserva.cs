using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Neovent.Models
{
    public class Reserva
    {
        [Key]
        public int IdReserva { get; set; }

        public int IdUsuario { get; set; }

        public int IdEspacio { get; set; }

        public DateTime FechaReserva { get; set; }

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFin { get; set; }

        public int IdEstadoReserva { get; set; }

        public DateTime FechaCreacion { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        [ForeignKey("IdEspacio")]
        public Espacio? Espacio { get; set; }

        public bool OcultoCliente { get; set; } = false;
    }
}