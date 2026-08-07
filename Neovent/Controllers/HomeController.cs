using Microsoft.AspNetCore.Mvc;
using Neovent.Models;
using System.Diagnostics;

namespace Neovent.Controllers
{
    public class HomeController : Controller
    {
        // Muestra la página principal del sistema.
        public IActionResult Index()
        {
            return View();
        }

        // Muestra la página de privacidad.
        public IActionResult Privacy()
        {
            return View();
        }

        // Muestra la información del error cuando ocurre una excepción.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}