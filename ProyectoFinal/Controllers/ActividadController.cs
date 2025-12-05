using Microsoft.AspNetCore.Mvc;

namespace ProyectoFinal.Controllers
{
    public class ActividadController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
