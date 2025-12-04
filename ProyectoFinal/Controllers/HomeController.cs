using System.Diagnostics;
using ProyectoFinal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace ProyectoFinal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IntercambioCulturalContext _context;

        public HomeController(ILogger<HomeController> logger, IntercambioCulturalContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Página inicial (login)
        public IActionResult Index()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario != null)
            {
                return RedirectToAction("Main", "Home");
            }
            return View();
        }

        // Página principal protegida
        public async Task<IActionResult> Main()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario == null)
            {
                return RedirectToAction("Index", "Home");
            }

            // Cargar datos del usuario desde la BD
            var user = await _context.Usuarios
                .Where(u => u.IdUsuario == idUsuario.Value)
                .Select(u => new UserSummaryViewModel
                {
                    IdUsuario = u.IdUsuario,
                    UserName = u.UserName,
                    Email = u.Email
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                // Si el usuario no existe en BD, limpiar sesión y redirigir
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }

            // Pasar variables de sesión a la vista
            ViewData["SessionIdUsuario"] = idUsuario.Value;
            ViewData["SessionControls"] = HttpContext.Session.GetString("Controls") ?? "false";

            return View(user);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    // ViewModel para mostrar datos básicos del usuario en Main.cshtml
    public class UserSummaryViewModel
    {
        public int IdUsuario { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
    }
}