using Microsoft.AspNetCore.Mvc;

public class AjustesController : Controller
{
    public IActionResult Index()
    {
        // Si tu vista se llama Ajustes.cshtml
        return View("Ajustes");
    }
    public IActionResult TerminosCondiciones()
    {
        return View("TerminosCondiciones"); // Esto buscará Views/Ajustes/TerminosCondiciones.cshtml
    }
}
