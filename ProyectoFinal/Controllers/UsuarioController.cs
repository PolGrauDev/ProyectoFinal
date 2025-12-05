using Microsoft.AspNetCore.Mvc;

namespace ProyectoFinal.Controllers
{
    public class UsuarioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
