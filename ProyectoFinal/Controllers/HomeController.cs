using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;
using System.Threading.Tasks;
using System.Linq;

namespace ProyectoFinal.Controllers
{
    public class HomeController : Controller
    {
        private readonly IntercambioCulturalContext _context;

        public HomeController(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // Vista de login/registro
        public IActionResult Index()
        {
            ViewData["BodyClass"] = "login-background";
            return View();
        }

        // Vista principal tras login
        public async Task<IActionResult> Main()
        {
            ViewData["BodyClass"] = "main-background";

            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario == null)
            {
                return RedirectToAction("Index", "Home");
            }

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
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }

            HttpContext.Session.SetString("UserName", user.UserName ?? "Usuario");
            ViewData["SessionIdUsuario"] = idUsuario;
            ViewData["SessionControls"] = HttpContext.Session.GetString("Controls");

            return View(user);
        }

        // Logout seguro por POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }

    public class UserSummaryViewModel
    {
        public int IdUsuario { get; set; }
        public string? UserName { get; set; }   // nullable para evitar warnings
        public string? Email { get; set; }      // nullable para evitar warnings
    }
}