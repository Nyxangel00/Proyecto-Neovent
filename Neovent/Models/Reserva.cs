using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Neovent.Models
{
    // Representa las reservas realizadas dentro del sistema.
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

        // Relación con el usuario que realizó la reserva.
        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        // Relación con el espacio reservado.
        [ForeignKey("IdEspacio")]
        public Espacio? Espacio { get; set; }

        // Permite ocultar la reserva del historial del cliente sin eliminarla.
        public bool OcultoCliente { get; set; } = false;
    }
}