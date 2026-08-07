namespace Neovent.Models
{
    // Modelo utilizado para mostrar la información de errores.
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        // Indica si existe un identificador de la solicitud.
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}