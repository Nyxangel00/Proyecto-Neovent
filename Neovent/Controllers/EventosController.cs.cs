using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Neovent.Data;
using Neovent.Models;
using Neovent.Filters;

namespace Neovent.Controllers
{
    public class EventosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Eventos
        // Esta parte queda pública para que cualquier usuario pueda ver los eventos.
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Eventos.Include(e => e.Espacio);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Eventos/Details/5
        // Esta parte también queda pública para que el cliente pueda ver detalles del evento.
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evento = await _context.Eventos
                .Include(e => e.Espacio)
                .FirstOrDefaultAsync(m => m.IdEvento == id);

            if (evento == null)
            {
                return NotFound();
            }

            return View(evento);
        }

        // GET: Eventos/Create
        // Solo Administrador y Encargado pueden crear eventos.
        [AutorizarRol(1, 2)]
        public IActionResult Create()
        {
            ViewData["IdEspacio"] = new SelectList(_context.Espacios, "IdEspacio", "NombreEspacio");
            return View();
        }

        // POST: Eventos/Create
        // Solo Administrador y Encargado pueden guardar nuevos eventos.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Create([Bind("IdEvento,NombreEvento,Descripcion,Fecha,HoraInicio,HoraFin,CupoMaximo,IdEspacio,IdEstadoEvento")] Evento evento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(evento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdEspacio"] = new SelectList(_context.Espacios, "IdEspacio", "NombreEspacio", evento.IdEspacio);
            return View(evento);
        }

        // GET: Eventos/Edit/5
        // Solo Administrador y Encargado pueden entrar a editar.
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

            ViewData["IdEspacio"] = new SelectList(_context.Espacios, "IdEspacio", "NombreEspacio", evento.IdEspacio);
            return View(evento);
        }

        // POST: Eventos/Edit/5
        // Solo Administrador y Encargado pueden guardar cambios.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Edit(int id, [Bind("IdEvento,NombreEvento,Descripcion,Fecha,HoraInicio,HoraFin,CupoMaximo,IdEspacio,IdEstadoEvento")] Evento evento)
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
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["IdEspacio"] = new SelectList(_context.Espacios, "IdEspacio", "NombreEspacio", evento.IdEspacio);
            return View(evento);
        }

        // GET: Eventos/Delete/5
        // Solo Administrador y Encargado pueden entrar a eliminar.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evento = await _context.Eventos
                .Include(e => e.Espacio)
                .FirstOrDefaultAsync(m => m.IdEvento == id);

            if (evento == null)
            {
                return NotFound();
            }

            return View(evento);
        }

        // POST: Eventos/Delete/5
        // Solo Administrador y Encargado pueden confirmar eliminación.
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

        private bool EventoExists(int id)
        {
            return _context.Eventos.Any(e => e.IdEvento == id);
        }
    }
}