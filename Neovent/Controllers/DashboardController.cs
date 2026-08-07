using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Neovent.Data;
using Neovent.Filters;

namespace Neovent.Controllers
{
    // Permite el acceso únicamente a Administrador y Encargado.
    [AutorizarRol(1, 2)]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Obtiene la información general que se muestra en el panel principal.
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalEspacios = await _context.Espacios.CountAsync();
            ViewBag.TotalEventos = await _context.Eventos.CountAsync();
            ViewBag.TotalReservas = await _context.Reservas.CountAsync();

            // Cantidad de reservas según su estado.
            ViewBag.ReservasPendientes = await _context.Reservas
                .CountAsync(r => r.IdEstadoReserva == 1);

            ViewBag.ReservasConfirmadas = await _context.Reservas
                .CountAsync(r => r.IdEstadoReserva == 2);

            // Muestra las cinco reservas creadas más recientemente.
            ViewBag.UltimasReservas = await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.Espacio)
                .OrderByDescending(r => r.FechaCreacion)
                .Take(5)
                .ToListAsync();

            return View();
        }
    }
}