using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Neovent.Data;
using Neovent.Filters;
using Neovent.Models;

namespace Neovent.Controllers
{
    public class ReservasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Muestra todas las reservas al Administrador y Encargado.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Reservas
                .Include(r => r.Espacio)
                .Include(r => r.Usuario);

            return View(await applicationDbContext.ToListAsync());
        }

        // Muestra la información detallada de una reserva.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reserva = await _context.Reservas
                .Include(r => r.Espacio)
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.IdReserva == id);

            if (reserva == null)
            {
                return NotFound();
            }

            return View(reserva);
        }

        // Muestra el formulario para solicitar una reserva.
        public IActionResult Create()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

            if (idUsuario == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewData["IdEspacio"] = new SelectList(
                _context.Espacios,
                "IdEspacio",
                "NombreEspacio"
            );

            return View();
        }

        // Registra una nueva reserva después de validar fecha y horario.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("IdEspacio,FechaReserva,HoraInicio,HoraFin")] Reserva reserva)
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

            if (idUsuario == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            // No permite realizar reservas en fechas anteriores.
            if (reserva.FechaReserva.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "FechaReserva",
                    "No se puede realizar una reserva en una fecha pasada."
                );
            }

            // La hora final debe ser posterior a la hora de inicio.
            if (reserva.HoraFin <= reserva.HoraInicio)
            {
                ModelState.AddModelError(
                    "HoraFin",
                    "La hora final debe ser mayor que la hora inicial."
                );
            }

            // Verifica que el espacio no tenga otra reserva en el mismo horario.
            if (ModelState.IsValid)
            {
                bool existeReservaEnEseHorario = await _context.Reservas
                    .AnyAsync(r =>
                        r.IdEspacio == reserva.IdEspacio &&
                        r.FechaReserva.Date == reserva.FechaReserva.Date &&
                        (r.IdEstadoReserva == 1 || r.IdEstadoReserva == 2) &&
                        reserva.HoraInicio < r.HoraFin &&
                        reserva.HoraFin > r.HoraInicio
                    );

                if (existeReservaEnEseHorario)
                {
                    ModelState.AddModelError(
                        "",
                        "El espacio seleccionado ya tiene una reserva pendiente o confirmada en ese horario."
                    );
                }
            }

            if (ModelState.IsValid)
            {
                reserva.IdUsuario = idUsuario.Value;
                reserva.IdEstadoReserva = 1;
                reserva.FechaCreacion = DateTime.Now;

                _context.Add(reserva);
                await _context.SaveChangesAsync();

                TempData["MensajeReserva"] =
                    "La solicitud de reserva fue registrada correctamente.";

                return RedirectToAction("Index", "Home");
            }

            ViewData["IdEspacio"] = new SelectList(
                _context.Espacios,
                "IdEspacio",
                "NombreEspacio",
                reserva.IdEspacio
            );

            return View(reserva);
        }

        // Muestra el formulario para editar una reserva.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reserva = await _context.Reservas.FindAsync(id);

            if (reserva == null)
            {
                return NotFound();
            }

            ViewData["IdEspacio"] = new SelectList(
                _context.Espacios,
                "IdEspacio",
                "NombreEspacio",
                reserva.IdEspacio
            );

            ViewData["IdUsuario"] = new SelectList(
                _context.Usuarios,
                "IdUsuario",
                "NombreCompleto",
                reserva.IdUsuario
            );

            return View(reserva);
        }

        // Guarda los cambios realizados en una reserva.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdReserva,IdUsuario,IdEspacio,FechaReserva,HoraInicio,HoraFin,IdEstadoReserva,FechaCreacion")] Reserva reserva)
        {
            if (id != reserva.IdReserva)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reserva);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservaExists(reserva.IdReserva))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["IdEspacio"] = new SelectList(
                _context.Espacios,
                "IdEspacio",
                "NombreEspacio",
                reserva.IdEspacio
            );

            ViewData["IdUsuario"] = new SelectList(
                _context.Usuarios,
                "IdUsuario",
                "NombreCompleto",
                reserva.IdUsuario
            );

            return View(reserva);
        }

        // Muestra la confirmación antes de eliminar una reserva.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reserva = await _context.Reservas
                .Include(r => r.Espacio)
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.IdReserva == id);

            if (reserva == null)
            {
                return NotFound();
            }

            return View(reserva);
        }

        // Elimina la reserva seleccionada.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);

            if (reserva != null)
            {
                _context.Reservas.Remove(reserva);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Muestra únicamente las reservas del cliente que inició sesión.
        public async Task<IActionResult> MisReservas()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

            if (idUsuario == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var reservasUsuario = await _context.Reservas
                .Include(r => r.Espacio)
                .Include(r => r.Usuario)
                .Where(r =>
                    r.IdUsuario == idUsuario.Value &&
                    r.OcultoCliente == false
                )
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();

            return View(reservasUsuario);
        }

        // Permite al cliente cancelar una de sus propias reservas.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelarMiReserva(int id)
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

            if (idUsuario == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r =>
                    r.IdReserva == id &&
                    r.IdUsuario == idUsuario.Value
                );

            if (reserva == null)
            {
                return NotFound();
            }

            if (reserva.IdEstadoReserva == 3 ||
                reserva.IdEstadoReserva == 4)
            {
                TempData["MensajeMisReservas"] =
                    "Esta reserva ya no se puede cancelar.";

                return RedirectToAction("MisReservas");
            }

            reserva.IdEstadoReserva = 3;

            _context.Update(reserva);
            await _context.SaveChangesAsync();

            TempData["MensajeMisReservas"] =
                "La reserva fue cancelada correctamente.";

            return RedirectToAction("MisReservas");
        }

        // Oculta una reserva cancelada o finalizada del historial del cliente.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OcultarMiReserva(int id)
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

            if (idUsuario == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r =>
                    r.IdReserva == id &&
                    r.IdUsuario == idUsuario.Value
                );

            if (reserva == null)
            {
                return NotFound();
            }

            if (reserva.IdEstadoReserva != 3 &&
                reserva.IdEstadoReserva != 4)
            {
                TempData["MensajeMisReservas"] =
                    "Solo puedes ocultar reservas canceladas o finalizadas.";

                return RedirectToAction("MisReservas");
            }

            reserva.OcultoCliente = true;

            _context.Update(reserva);
            await _context.SaveChangesAsync();

            TempData["MensajeMisReservas"] =
                "La reserva fue eliminada de tu historial.";

            return RedirectToAction("MisReservas");
        }

        // Oculta todas las reservas canceladas o finalizadas del historial.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LimpiarHistorial()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

            if (idUsuario == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var reservas = await _context.Reservas
                .Where(r =>
                    r.IdUsuario == idUsuario.Value &&
                    r.OcultoCliente == false &&
                    (r.IdEstadoReserva == 3 || r.IdEstadoReserva == 4)
                )
                .ToListAsync();

            foreach (var reserva in reservas)
            {
                reserva.OcultoCliente = true;
            }

            await _context.SaveChangesAsync();

            TempData["MensajeMisReservas"] =
                "El historial de reservas canceladas y finalizadas fue limpiado.";

            return RedirectToAction("MisReservas");
        }

        // Permite cambiar el estado de una reserva desde el panel administrativo.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> CambiarEstado(
            int id,
            int nuevoEstado)
        {
            var reserva = await _context.Reservas.FindAsync(id);

            if (reserva == null)
            {
                return NotFound();
            }

            if (nuevoEstado < 1 || nuevoEstado > 4)
            {
                TempData["MensajeReservas"] =
                    "El estado seleccionado no es válido.";

                return RedirectToAction(nameof(Index));
            }

            reserva.IdEstadoReserva = nuevoEstado;

            _context.Update(reserva);
            await _context.SaveChangesAsync();

            TempData["MensajeReservas"] =
                "El estado de la reserva fue actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // Comprueba si la reserva existe en la base de datos.
        private bool ReservaExists(int id)
        {
            return _context.Reservas.Any(r => r.IdReserva == id);
        }
    }
}