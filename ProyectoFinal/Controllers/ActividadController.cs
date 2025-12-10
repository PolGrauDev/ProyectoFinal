using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models.ViewModels.ActividadViewModel;
using System.Globalization;

namespace ProyectoFinal.Controllers
{
    public class ActividadController : Controller
    {
        private readonly ActividadDAL _actividadDAL;

        public ActividadController(ActividadDAL actividadDAL)
        {
            _actividadDAL = actividadDAL;
        }

        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("IdUsuario");

            var actividades = await _actividadDAL.GetActividadesAsync();

            var vm = actividades.Select(a => new ActividadViewModel
            {
                IdActividad = a.IdActividad,
                NomActividad = a.NomActividad,
                Resumen = a.Descripcion.Length > 120
                    ? a.Descripcion.Substring(0, 120) + "..."
                    : a.Descripcion,

                FechaTexto = a.FchActividad
                    .ToDateTime(TimeOnly.MinValue)
                    .ToString("dd/MM/yyyy", new CultureInfo("es-ES")),

                Ubicacion = a.Ubicacion,

                ImagenUrl = string.IsNullOrEmpty(a.Imagen)
                    ? "/img/Avatars/avatar.png"
                    : a.Imagen,

                AnfitrionNombre = a.FkAnfitrionNavigation?.UserName ?? "Anfitrión",
                IdiomaNombre = a.FkIdiomaNavigation?.Idioma1 ?? "",

                ParticipantsCount = a.ActividadUsuarios.Count,

                IsUserJoined = userId != null &&
                    a.ActividadUsuarios.Any(u => u.FkUsuario == userId)
            }).ToList();

            return View(vm);
        }
    }
}
