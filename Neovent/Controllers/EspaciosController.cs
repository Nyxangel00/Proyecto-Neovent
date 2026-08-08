using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Neovent.Data;
using Neovent.Filters;
using Neovent.Models;

namespace Neovent.Controllers
{
    public class EspaciosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EspaciosController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Muestra la lista de espacios disponibles.
        public async Task<IActionResult> Index()
        {
            return View(await _context.Espacios.ToListAsync());
        }

        // Muestra la información detallada de un espacio.
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var espacio = await _context.Espacios
                .FirstOrDefaultAsync(e => e.IdEspacio == id);

            if (espacio == null)
            {
                return NotFound();
            }

            return View(espacio);
        }

        // Muestra el formulario para crear un espacio.
        [AutorizarRol(1, 2)]
        public IActionResult Create()
        {
            return View();
        }

        // Guarda un nuevo espacio.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Create(
            [Bind("IdEspacio,NombreEspacio,TipoEspacio,Capacidad,Descripcion,Estado")] Espacio espacio,
            IFormFile? ImagenArchivo)
        {
            if (ModelState.IsValid)
            {
                if (ImagenArchivo != null && ImagenArchivo.Length > 0)
                {
                    string carpeta = Path.Combine(
                        _environment.WebRootPath,
                        "images",
                        "espacios"
                    );

                    if (!Directory.Exists(carpeta))
                    {
                        Directory.CreateDirectory(carpeta);
                    }

                    string nombreArchivo =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(ImagenArchivo.FileName);

                    string rutaCompleta =
                        Path.Combine(carpeta, nombreArchivo);

                    using (var stream = new FileStream(
                        rutaCompleta,
                        FileMode.Create))
                    {
                        await ImagenArchivo.CopyToAsync(stream);
                    }

                    espacio.Imagen = nombreArchivo;
                }

                _context.Add(espacio);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(espacio);
        }

        // Muestra el formulario para editar un espacio.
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

        // Guarda los cambios realizados en un espacio.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdEspacio,NombreEspacio,TipoEspacio,Capacidad,Descripcion,Estado")] Espacio espacio)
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

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(espacio);
        }

        // Muestra la confirmación antes de eliminar un espacio.
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var espacio = await _context.Espacios
                .FirstOrDefaultAsync(e => e.IdEspacio == id);

            if (espacio == null)
            {
                return NotFound();
            }

            return View(espacio);
        }

        // Elimina el espacio si no tiene eventos o reservas asociados.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AutorizarRol(1, 2)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var espacio = await _context.Espacios.FindAsync(id);

            if (espacio == null)
            {
                return NotFound();
            }

            var tieneEventos = await _context.Eventos
                .AnyAsync(e => e.IdEspacio == id);

            var tieneReservas = await _context.Reservas
                .AnyAsync(r => r.IdEspacio == id);

            if (tieneEventos || tieneReservas)
            {
                TempData["MensajeEspacios"] =
                    "No se puede eliminar este espacio porque tiene eventos o reservas asociados.";

                return RedirectToAction(nameof(Index));
            }

            _context.Espacios.Remove(espacio);
            await _context.SaveChangesAsync();

            TempData["MensajeEspacios"] =
                "El espacio fue eliminado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // Comprueba si el espacio todavía existe en la base de datos.
        private bool EspacioExists(int id)
        {
            return _context.Espacios.Any(e => e.IdEspacio == id);
        }
    }
}