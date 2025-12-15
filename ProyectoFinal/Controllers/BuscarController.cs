using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.Controllers
{
    public class BuscarController : Controller
    {
        private readonly IntercambioCulturalContext _context;

        public BuscarController(IntercambioCulturalContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Autocomplete(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Json(new { actividades = Array.Empty<object>(), usuarios = Array.Empty<object>() });

            // Actividades
            var actividades = await _context.Actividads
                .Include(a => a.FkAnfitrionNavigation)
                .Where(a => a.NomActividad.Contains(q))
                .Select(a => new
                {
                    id = a.IdActividad,
                    nombre = a.NomActividad,
                    imagen = string.IsNullOrEmpty(a.Imagen)
                        ? "/img/avatars/default-actividad.png"
                        : a.Imagen,
                    anfitrion = a.FkAnfitrionNavigation.UserName,
                    url = Url.Action("DetalleActividad", "Actividad", new { idActividad = a.IdActividad }) // <-- URL segura
                })
                .Take(5)
                .ToListAsync();

            // Usuarios
            var usuarios = await _context.Usuarios
                .Where(u => u.UserName.Contains(q))
                .Select(u => new
                {
                    id = u.IdUsuario,
                    nombre = u.UserName,
                    avatar = string.IsNullOrEmpty(u.FotoPerfil)
                        ? "/img/avatars/default-user.png"
                        : u.FotoPerfil,
                    url = Url.Action("PerfilUsuario", "Usuario", new { id = u.IdUsuario }) // <-- URL segura
                })
                .Take(5)
                .ToListAsync();

            return Json(new { actividades, usuarios });
        }
    }
}
