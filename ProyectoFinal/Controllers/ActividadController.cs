using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels.ActividadViewModel;

namespace ProyectoFinal.Controllers
{
    public class ActividadController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        public IActionResult CrearActividad()
        {
            IdiomaDAL idiomaDAL = new IdiomaDAL();
            var model = idiomaDAL.GetAllIdiomas();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CrearActividad(CrearActividadViewModel model)
        {
            if (ModelState.IsValid)
            {
                ActividadDAL actividadDAL = new ActividadDAL();
                Actividad actividad = new Actividad
                {
                    FkAnfitrion = model.Anfitrion.IdUsuario,
                    //FkIdioma = model.IdiomaActividad,
                    NomActividad = model.NomActividad,
                    Descripcion = model.Descripcion,
                    FchPublicacion = DateTime.Now,
                    FchActividad = model.FchActividad,
                    Ubicacion = model.Ubicacion,
                    Imagen = model.Imagen
                };

                if (actividad == null)
                    return View(model);

                if(!actividadDAL.ActividadExists(actividad.IdActividad, actividad.NomActividad, actividad.FchActividad))
                    return View(model);

                actividadDAL.InsertarActividad(actividad);
                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }

        [ValidateAntiForgeryToken]
        public IActionResult DetalleActividad()
        {
            ActividadDAL actividadDAL = new ActividadDAL();

            Actividad actividad = actividadDAL.GetActividadByID(1);
            if (actividad == null)
                return RedirectToAction("Index", "Home");

            IdiomaDAL idiomaDaL = new IdiomaDAL();

            Idioma idioma = idiomaDaL.GetIdiomaByID(actividad.FkIdioma);
            if (idioma == null)
                return RedirectToAction("Index", "Home");

            UserDAL userDAL = new UserDAL();

            Usuario Anfitrion = userDAL.GetUserByID(actividad.FkAnfitrion);
            if (Anfitrion == null)
                return RedirectToAction("Index", "Home");

            List<Usuario> participantes = new List<Usuario>(); 
            participantes = userDAL.GetParticipantesActividad(actividad.IdActividad);

            DetalleActividadViewModel model = new DetalleActividadViewModel();
            model.actividadVM = actividad;
            model.IdiomaVM = idioma;
            model.AnfitrionVM = Anfitrion;
            model.ParticipantesActividad = participantes;

            return View(model);
        }
    }
}
