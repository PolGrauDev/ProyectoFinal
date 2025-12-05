using Microsoft.AspNetCore.Mvc;

namespace ProyectoFinal.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
