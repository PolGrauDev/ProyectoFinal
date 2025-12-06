using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ProyectoFinal.Models.ViewModels;
using ProyectoFinal.DAL;
using System.Threading.Tasks;

namespace ProyectoFinal.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserDAL _userDAL;

        public HomeController(UserDAL userDAL)
        {
            _userDAL = userDAL;
        }

        public IActionResult Index()
        {
            ViewData["BodyClass"] = "login-background";
            return View();
        }

        public async Task<IActionResult> Main()
        {
            ViewData["BodyClass"] = "main-background";

            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (!idUsuario.HasValue)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = await _userDAL.GetUserByIdAsync(idUsuario.Value);

            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }

            var summaryUser = new UserSummaryViewModel
            {
                UserName = user.UserName,
                Email = user.Email,
                IdUsuario = user.IdUsuario
            };

            HttpContext.Session.SetString("UserName", user.UserName ?? "Usuario");
            HttpContext.Session.SetString("UserEmail", user.Email ?? "");
            ViewData["SessionIdUsuario"] = idUsuario;
            ViewData["SessionControls"] = HttpContext.Session.GetString("Controls");

            return View(summaryUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}