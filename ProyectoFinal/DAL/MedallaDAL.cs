using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Interfaces;
using ProyectoFinal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.DAL
{
    public class MedallaDAL : IBadgeRepository
    {
        private readonly IntercambioCulturalContext _context;
        public MedallaDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Medalla>> GetByUserIdAsync(int userId)
        {
            // Relacion UsuarioMedalla -> Medalla
            var query = from um in _context.UsuarioMedallas
                        where um.FkUsuario == userId
                        join m in _context.Medallas on um.FkMedalla equals m.IdMedalla
                        select m;

            return await query.ToListAsync();
        }
    }
}
