using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Interfaces;
using ProyectoFinal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.DAL
{
    public class ActividadDAL : IActivityRepository
    {
        private readonly IntercambioCulturalContext _context;
        public ActividadDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Actividad>> GetByHostIdAsync(int hostId)
        {
            var query = _context.Actividads
                .Where(a => a.FkAnfitrion == hostId);

            return await query.ToListAsync();
        }
    }
}
