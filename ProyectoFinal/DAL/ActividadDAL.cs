using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class ActividadDAL
    {
        private readonly IntercambioCulturalContext _context;

        public ActividadDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // TRAER TODAS LAS ACTIVIDADES (CON RELACIONES)
        public async Task<List<Actividad>> GetActividadesAsync()
        {
            return await _context.Actividads
                .Include(a => a.FkAnfitrionNavigation)
                .Include(a => a.FkIdiomaNavigation)
                .Include(a => a.ActividadUsuarios)
                .AsNoTracking()
                .OrderByDescending(a => a.FchPublicacion)
                .ToListAsync();
        }

        // UNA ACTIVIDAD POR ID
        public async Task<Actividad?> GetActividadByIdAsync(int id)
        {
            return await _context.Actividads
                .Include(a => a.FkAnfitrionNavigation)
                .Include(a => a.FkIdiomaNavigation)
                .Include(a => a.ActividadUsuarios)
                .FirstOrDefaultAsync(a => a.IdActividad == id);
        }
    }
}
