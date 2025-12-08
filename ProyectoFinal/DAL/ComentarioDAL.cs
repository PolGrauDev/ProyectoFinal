using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Interfaces;
using ProyectoFinal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.DAL
{
    public class ComentarioDAL : ICommentRepository
    {
        private readonly IntercambioCulturalContext _context;
        public ComentarioDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comentario>> GetByUserIdAsync(int userId)
        {
            var query = _context.Comentarios
                .Where(c => c.FkUsuario == userId);

            return await query.ToListAsync();
        }
    }
}
