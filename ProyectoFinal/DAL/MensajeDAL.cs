using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.DAL
{
    public class MensajeDAL
    {
        private readonly IntercambioCulturalContext _context;

        public MensajeDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        public async Task<bool> ActivityExistsAsync(int idActividad)
        {
            return await _context.Actividads.AnyAsync(a => a.IdActividad == idActividad);
        }

        public async Task<string?> GetActivityNameAsync(int idActividad)
        {
            return await _context.Actividads
                .Where(a => a.IdActividad == idActividad)
                .Select(a => a.NomActividad)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UserHasAccessAsync(int idActividad, int idUsuario)
        {
            var isHost = await _context.Actividads
                .AnyAsync(a => a.IdActividad == idActividad && a.FkAnfitrion == idUsuario);

            if (isHost)
            {
                return true;
            }

            var isParticipant = await _context.ActividadUsuarios
                .AnyAsync(au => au.FkActividad == idActividad && au.FkUsuario == idUsuario);

            return isParticipant;
        }

        public async Task<bool> IsHostAsync(int idActividad, int idUsuario)
        {
            return await _context.Actividads
                .AnyAsync(a => a.IdActividad == idActividad && a.FkAnfitrion == idUsuario);
        }

        public async Task<List<Mensaje>> GetMessagesAsync(int idActividad)
        {
            return await _context.Mensajes
                .Where(m => m.FkActividad == idActividad)
                .Include(m => m.FkUsuarioNavigation)
                .OrderBy(m => m.FechaMensaje)
                .ToListAsync();
        }

        public async Task AddMessageAsync(Mensaje mensaje)
        {
            _context.Mensajes.Add(mensaje);
            await _context.SaveChangesAsync();
        }
    }
}
