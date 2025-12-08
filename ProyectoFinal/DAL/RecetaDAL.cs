using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Interfaces;
using ProyectoFinal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.DAL
{
    public class RecetaDAL : IRecipeRepository
    {
        private readonly IntercambioCulturalContext _context;
        public RecetaDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Recetum>> GetByAuthorIdAsync(int authorId)
        {
            var query = _context.Receta
                .Where(r => r.FkAutorReceta == authorId);

            return await query.ToListAsync();
        }
    }
}
