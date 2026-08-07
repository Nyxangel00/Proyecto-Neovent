using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Neovent.Data;
using Neovent.Filters;
using Neovent.Models;

namespace Neovent.Controllers
{
    public class EventosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Muestra la lista de eventos junto con el espacio asignado.
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Eventos
                .Include(e => e.Espacio);

            return View(await applicationDbContext.ToListAsync());
        }

        // Muestra la información detallada de un evento.
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evento = await _context.Eventos
                .Include(e => e.Espacio)
                .FirstOrDefaultAsync(e => e.IdEvento == id);

            if (evento == null)
            {
                return NotFound();
            }

            return View(evento);
        }

        // Muestra el formulario para crear un evento.
        [AutorizarRol(1, 2)]
        public IActionResult Create()
        {
            ViewData["IdEspacio"] = new SelectList(
                _context.Espacios,
                "IdEspacio",
                "NombreEspacio"
            );

            return View();
        }

        // Guarda un nuevo evento en la base de datos.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Create(
            [Bind("IdEvento,NombreEvento,Descripcion,Fecha,HoraInicio,HoraFin,CupoMaximo,IdEspacio,IdEstadoEvento")] Evento evento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(evento);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["IdEspacio"] = new SelectList(
                _context.Espacios,
                "IdEspacio",
                "NombreEspacio",
                evento.IdEspacio
            );

            return View(evento);
        }

        // Muestra el formulario para editar un evento.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evento = await _context.Eventos.FindAsync(id);

            if (evento == null)
            {
                return NotFound();
            }

            ViewData["IdEspacio"] = new SelectList(
                _context.Espacios,
                "IdEspacio",
                "NombreEspacio",
                evento.IdEspacio
            );

            return View(evento);
        }

        // Guarda los cambios realizados en un evento.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdEvento,NombreEvento,Descripcion,Fecha,HoraInicio,HoraFin,CupoMaximo,IdEspacio,IdEstadoEvento")] Evento evento)
        {
            if (id != evento.IdEvento)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(evento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventoExists(evento.IdEvento))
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
                evento.IdEspacio
            );

            return View(evento);
        }

        // Muestra la confirmación antes de eliminar un evento.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evento = await _context.Eventos
                .Include(e => e.Espacio)
                .FirstOrDefaultAsync(e => e.IdEvento == id);

            if (evento == null)
            {
                return NotFound();
            }

            return View(evento);
        }

        // Elimina el evento seleccionado.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);

            if (evento != null)
            {
                _context.Eventos.Remove(evento);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Comprueba si el evento existe en la base de datos.
        private bool EventoExists(int id)
        {
            return _context.Eventos.Any(e => e.IdEvento == id);
        }
    }
}