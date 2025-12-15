using Microsoft.AspNetCore.Mvc;
namespace ProyectoFinal.Controllers
{
    public class HelpController : Controller
    {
        // GET: /Help/Help
        public IActionResult Help()
        {
            return View();
        }
    }
}
