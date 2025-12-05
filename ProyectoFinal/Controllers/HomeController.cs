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

        public IActionResult Index()
        {
            ViewData["BodyClass"] = "login-background";
            return View();
        }

        public async Task<IActionResult> Main()
        {
            ViewData["BodyClass"] = "main-background";

            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = await _userDal.GetUserByIdAsync(idUsuario.Value);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}