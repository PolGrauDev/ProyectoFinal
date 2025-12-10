using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ProyectoFinal.DAL;
using ProyectoFinal.Models.ViewModels;
using System.Threading.Tasks;

namespace ProyectoFinal.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserDAL _userDal;

        public HomeController(UserDAL userDal)
        {
            _userDal = userDal;
        }

        // GET: /Home/Index
        public IActionResult Index()
        {
            // Vista de login/registro
            return View();
        }

        // GET: /Home/Main
        public async Task<IActionResult> Main()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (!idUsuario.HasValue)
            {
                // Si no hay sesión, volver al login
                return RedirectToAction("Index");
            }

            // Validar si el perfil está completo
            var isComplete = await _userDal.IsProfileCompleteAsync(idUsuario.Value);

            HttpContext.Session.SetString("ProfileComplete", isComplete ? "true" : "false");
            HttpContext.Session.SetString("Controls", isComplete ? "true" : "false");

            if (!isComplete)
            {
                // Redirigir a ModificarPerfil si está incompleto
                return RedirectToAction("ModificarPerfil", "Usuario", new { id = idUsuario.Value });
            }

            // Cargar datos básicos del usuario
            var user = await _userDal.GetByIdAsync(idUsuario.Value);
            if (user == null)
            {
                // Si el usuario no existe, volver al login
                return RedirectToAction("Index");
            }

            var vm = new UserSummaryViewModel
            {
                IdUsuario = user.IdUsuario,
                UserName = user.UserName,
                Email = user.Email
            };

            // Pasar variables de sesión a la vista
            ViewData["SessionIdUsuario"] = idUsuario.Value;
            ViewData["SessionControls"] = HttpContext.Session.GetString("Controls");

            return View(vm);
        }

        // POST: /Home/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}