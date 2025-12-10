using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels.ActividadViewModel;
using System.Reflection.Metadata.Ecma335;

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

        [HttpGet]
        public IActionResult CrearActividad()
        {
            CrearActividadViewModel model = new CrearActividadViewModel();

            model.IdiomasDisponibles = _idiomaDAL.GetAllIdiomas();
            model.FchActividad = DateOnly.FromDateTime(DateTime.Now);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CrearActividad(CrearActividadViewModel model)
        {
            var IdUsuario = HttpContext.Session.GetInt32("IdUsuario");
            model.FkAnfitrion = (int)IdUsuario;
            model.FchPublicacion = DateTime.Now;

            if (!ModelState.IsValid)
            {
                model.IdiomasDisponibles = _idiomaDAL.GetAllIdiomas();

                model.FchActividad = model.FchActividad == DateOnly.FromDateTime(DateTime.Now) ? DateOnly.FromDateTime(DateTime.Now) : model.FchActividad;

                return View(model);
            }

            if (model.ImagenActividad != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/imgActividad");
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagenActividad.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImagenActividad.CopyTo(fileStream);
                }
                model.ImagenActividadURL = "/img/imgActividad/" + uniqueFileName;
            }
            else
            {
                ModelState.AddModelError("", "Error al Cargar la Imagen");
                return View(model);
            }

            if (model.Ubicacion == null)
            {
                ModelState.AddModelError("", "Falta la Ubicación");
                return View(model);
            }

            Actividad actividad = new Actividad
            {
                FkAnfitrion = model.FkAnfitrion,
                FkIdioma = model.FkIdioma,
                NomActividad = model.NomActividad,
                Descripcion = model.Descripcion,
                FchPublicacion = model.FchPublicacion,
                FchActividad = model.FchActividad,
                Ubicacion = model.Ubicacion,
                Imagen = model.ImagenActividadURL
            };

            if (_actividadDAL.ActividadExists(actividad.IdActividad, actividad.NomActividad, actividad.FchActividad)
                || actividad == null)
            {
                ModelState.AddModelError("", "La Actividad ya existe o hay un error en los datos proporcionados.");
                return View(model);
            }

            if (_actividadDAL.InsertarActividad(actividad))
                return RedirectToAction("Index", "Home");
            else
                return View(model);
        }

        public async Task<IActionResult> DetalleActividad()
        {

            Actividad actividad = await _actividadDAL.GetActividadByID(42);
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
