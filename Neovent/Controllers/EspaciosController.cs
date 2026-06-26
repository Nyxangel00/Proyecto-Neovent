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
    public class EspaciosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EspaciosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Espacios
        // Esta parte queda pública para que cualquier usuario pueda ver los espacios.
        public async Task<IActionResult> Index()
        {
            return View(await _context.Espacios.ToListAsync());
        }

        // GET: Espacios/Details/5
        // Esta parte también queda pública para que el cliente pueda ver detalles del espacio.
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var espacio = await _context.Espacios
                .FirstOrDefaultAsync(m => m.IdEspacio == id);

            if (espacio == null)
            {
                return NotFound();
            }

            return View(espacio);
        }

        // GET: Espacios/Create
        // Solo Administrador y Encargado pueden crear espacios.
        [AutorizarRol(1, 2)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Espacios/Create
        // Solo Administrador y Encargado pueden guardar nuevos espacios.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Create([Bind("IdEspacio,NombreEspacio,TipoEspacio,Capacidad,Descripcion,Estado")] Espacio espacio)
        {
            if (ModelState.IsValid)
            {
                _context.Add(espacio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(espacio);
        }

        // GET: Espacios/Edit/5
        // Solo Administrador y Encargado pueden entrar a editar.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var espacio = await _context.Espacios.FindAsync(id);

            if (espacio == null)
            {
                return NotFound();
            }

            return View(espacio);
        }

        // POST: Espacios/Edit/5
        // Solo Administrador y Encargado pueden guardar cambios.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Edit(int id, [Bind("IdEspacio,NombreEspacio,TipoEspacio,Capacidad,Descripcion,Estado")] Espacio espacio)
        {
            if (id != espacio.IdEspacio)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(espacio);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EspacioExists(espacio.IdEspacio))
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

            return View(espacio);
        }

        // GET: Espacios/Delete/5
        // Solo Administrador y Encargado pueden entrar a eliminar.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var espacio = await _context.Espacios
                .FirstOrDefaultAsync(m => m.IdEspacio == id);

            if (espacio == null)
            {
                return NotFound();
            }

            return View(espacio);
        }

        // POST: Espacios/Delete/5
        // Solo Administrador y Encargado pueden confirmar eliminación.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var espacio = await _context.Espacios.FindAsync(id);

            if (espacio != null)
            {
                _context.Espacios.Remove(espacio);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EspacioExists(int id)
        {
            return _context.Espacios.Any(e => e.IdEspacio == id);
        }
    }
}