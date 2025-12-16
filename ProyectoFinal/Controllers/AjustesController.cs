using Microsoft.AspNetCore.Mvc;

public class AjustesController : Controller
{
    public IActionResult TerminosCondiciones()
    {
        return View("TerminosCondiciones"); // Esto buscará Views/Ajustes/TerminosCondiciones.cshtml
    }

    public IActionResult Ajustes()
    {
        return View();
    }
}
