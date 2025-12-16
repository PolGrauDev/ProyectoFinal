using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.DAL
{
    public class ActividadDAL
    {
        private readonly IntercambioCulturalContext _context;

        public ActividadDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }


        public Task<Actividad>? GetActividadByID(int id)
        {
            try
            {
                return _context.Actividads.FirstOrDefaultAsync(a => a.IdActividad == id);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool ActividadExists(int id, string nombreActividad, DateOnly fechaActividad)
        {
            try
            {
                if (_context.Actividads.Any(a => a.IdActividad == id || (a.NomActividad == nombreActividad && a.FchActividad == fechaActividad)))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool InsertarActividad(Actividad actividad)
        {
            try
        {
                _context.Actividads.Add(actividad);
                _context.SaveChanges();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Actividad>> GetByHostIdAsync(int hostId)
        {
            var query = _context.Actividads
                .Where(a => a.FkAnfitrion == hostId);

            return await query.ToListAsync();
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

        public List<Intere> GetInteresesToAList()
        {
            try
            {
                List<Intere> intereses = _context.Interes.ToList();
                return intereses;
            }
            catch (Exception)
            {
                return new List<Intere>();
            }
        }

        public List<ActividadUsuario> GetParticipantesInActividad(int IdActividad)
        {
            try
            {
                List<ActividadUsuario> participantes = _context.ActividadUsuarios
                                                       .Where(aFk => aFk.FkActividad == IdActividad).ToList();
                return participantes;
            }
            catch (Exception)
            {
                return new List<ActividadUsuario>();
            }
        }

        public bool UnirUsuarioActividad(int idActividad, int idUsuario)
        {
            try
            {
                var actividadUsuario = new ActividadUsuario
                {
                    FkActividad = idActividad,
                    FkUsuario = idUsuario
                };

                _context.ActividadUsuarios.Add(actividadUsuario);
                _context.SaveChanges();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
