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

        // Muestra la pantalla de inicio de sesión.
        public IActionResult Login()
        {
            return View();
        }

        // Valida las credenciales e inicia la sesión del usuario.
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.Correo == model.Correo &&
                    u.Contrasena == model.Contrasena &&
                    u.Estado == true);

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
            HttpContext.Session.SetString(
                "NombreRol",
                rol != null ? rol.NombreRol : "Sin rol"
            );

            // Administrador y encargado ingresan al panel principal.
            if (usuario.IdRol == 1 || usuario.IdRol == 2)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return RedirectToAction("Index", "Home");
        }

        // Muestra el formulario de registro.
        public IActionResult Registro()
        {
            return View();
        }

        // Registra un nuevo cliente en el sistema.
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

            TempData["Mensaje"] =
                "Registro realizado correctamente. Ahora puede iniciar sesión.";

            return RedirectToAction("Login");
        }

        // Muestra la confirmación para eliminar la cuenta del cliente.
        [HttpGet]
        public async Task<IActionResult> EliminarCuenta()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            var idRol = HttpContext.Session.GetInt32("IdRol");

            if (idUsuario == null)
            {
                return RedirectToAction("Login");
            }

            // Esta opción está disponible únicamente para clientes.
            if (idRol != 3)
            {
                return RedirectToAction("AccesoDenegado");
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == idUsuario.Value &&
                    u.Estado == true);

            if (usuario == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            ViewBag.NombreUsuario = usuario.NombreCompleto;

            return View();
        }

        // Realiza la eliminación lógica de la cuenta.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminarCuenta()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            var idRol = HttpContext.Session.GetInt32("IdRol");

            if (idUsuario == null)
            {
                return RedirectToAction("Login");
            }

            // Impide que administrador o encargado utilicen esta opción.
            if (idRol != 3)
            {
                return RedirectToAction("AccesoDenegado");
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario.Value);

            if (usuario == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            // Se conserva el IdUsuario para mantener el historial de reservas.
            usuario.NombreCompleto = "Cuenta eliminada";
            usuario.Correo = $"eliminada_{usuario.IdUsuario}@neovent.local";
            usuario.Contrasena = Guid.NewGuid().ToString("N");
            usuario.Estado = false;

            await _context.SaveChangesAsync();

            // Finaliza la sesión después de eliminar la cuenta.
            HttpContext.Session.Clear();

            TempData["Mensaje"] = "Tu cuenta fue eliminada correctamente.";

            return RedirectToAction("Login");
        }

        // Cierra la sesión actual.
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // Muestra la vista cuando el usuario no tiene permisos.
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}