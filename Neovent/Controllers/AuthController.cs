using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Neovent.Data;
using Neovent.Models;
using Neovent.ViewModels;

namespace Neovent.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == model.Correo && u.Contrasena == model.Contrasena);

            if (usuario == null)
            {
                ViewBag.Error = "Correo o contraseña incorrectos.";
                return View(model);
            }

            var rol = await _context.Roles
                .FirstOrDefaultAsync(r => r.IdRol == usuario.IdRol);

            HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
            HttpContext.Session.SetString("NombreUsuario", usuario.NombreCompleto);
            HttpContext.Session.SetInt32("IdRol", usuario.IdRol);
            HttpContext.Session.SetString("NombreRol", rol != null ? rol.NombreRol : "Sin rol");

            if (usuario.IdRol == 1 || usuario.IdRol == 2)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existeCorreo = await _context.Usuarios
                .AnyAsync(u => u.Correo == model.Correo);

            if (existeCorreo)
            {
                ViewBag.Error = "Ya existe un usuario registrado con ese correo.";
                return View(model);
            }

            var usuario = new Usuario
            {
                NombreCompleto = model.NombreCompleto,
                Correo = model.Correo,
                Contrasena = model.Contrasena,
                IdRol = 3,
                Estado = true,
                FechaRegistro = DateTime.Now
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Registro realizado correctamente. Ahora puede iniciar sesión.";

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }

}