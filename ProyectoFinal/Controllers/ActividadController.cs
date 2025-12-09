using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels.ActividadViewModel;

namespace ProyectoFinal.Controllers
{
    public class ActividadController : Controller
    {
        private readonly ActividadDAL _actividadDAL;
        private readonly IdiomaDAL _idiomaDAL;
        private readonly UserDAL _userDAL;

        public ActividadController(ActividadDAL actividadDAL, IdiomaDAL idiomaDAL, UserDAL userDAL)
        {
            _actividadDAL = actividadDAL;
            _idiomaDAL = idiomaDAL;
            _userDAL = userDAL;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CrearActividad()
        {
            List<Idioma> idioma = _idiomaDAL.GetAllIdiomas();

            CrearActividadViewModel model = new CrearActividadViewModel();

            model.IdiomaActividad = idioma;

            return View(model);
        }

        
        [ValidateAntiForgeryToken]
        public IActionResult CrearActividad(CrearActividadViewModel model)
        {
            if (ModelState.IsValid)
            {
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

                //if(!actividadDAL.ActividadExists(actividad.IdActividad, actividad.NomActividad, actividad.FchActividad))
                //    return View(model);

                //actividadDAL.InsertarActividad(actividad);
                //return RedirectToAction("Index", "Home");
            }
            return View(model);
        }

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DetalleActividad()
        {

            Actividad actividad = await _actividadDAL.GetActividadByID(1);
            if (actividad == null)
                return RedirectToAction("Index", "Home");

            Idioma idioma = await _idiomaDAL.GetIdiomaByID(actividad.FkIdioma);
            if (idioma == null)
                return RedirectToAction("Index", "Home");


            Usuario Anfitrion = await _userDAL.GetUserByIdAsync(actividad.FkAnfitrion);
            if (Anfitrion == null)
                return RedirectToAction("Index", "Home");

            List<Usuario> participantes = new List<Usuario>(); 
            participantes = _userDAL.GetParticipantesActividad(actividad.IdActividad);

            DetalleActividadViewModel model = new DetalleActividadViewModel();
            model.actividadVM = actividad;
            model.IdiomaVM = idioma;
            model.AnfitrionVM = Anfitrion;
            model.ParticipantesActividad = participantes;

            return View(model);
        }
    }
}
