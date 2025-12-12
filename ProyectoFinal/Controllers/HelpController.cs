using Microsoft.AspNetCore.Mvc;
namespace ProyectoFinal.Controllers
{
    public class HelpController : Controller
    {
        public IActionResult Help()
        {
            return View();
        }
    }
}
