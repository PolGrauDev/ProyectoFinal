using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class IdiomaDAL
    {
        private readonly IntercambioCulturalContext _context;
        private readonly ILogger<IdiomaDAL> _logger;

        public IdiomaDAL(IntercambioCulturalContext context, ILogger<IdiomaDAL> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Task<Idioma>? GetIdiomaByID(int id)
        {
            try 
            {
                return _context.Idiomas.FirstOrDefaultAsync(i => i.IdIdioma == id);

            }
            catch 
        {
                return null;
            }
        }

        public List<Idioma> GetAllIdiomas()
        {
            try
        {
                List<Idioma> idiomas = new List<Idioma>();
                idiomas = _context.Idiomas.ToList();

                return idiomas;
            }
            catch
            {
                return null;
            }
        }

        public Task<List<Idioma>> GetAllAsync()
        {
            return _context.Idiomas.OrderBy(i => i.Idioma1).ToListAsync();
        }

        public Task<int[]> GetUserLanguageIdsAsync(int userId)
        {
            return _context.IdiomaUsuarios
                .Where(iu => iu.FkUsuario == userId)
                .OrderBy(iu => iu.IdIdiomaUsuario)
                .Select(iu => iu.FkIdioma)
                .ToArrayAsync();
        }


        public async Task ReplaceUserLanguagesAsync(int userId, int[] languageIds)
        {
            // remove existing
            var existing = await _context.IdiomaUsuarios.Where(iu => iu.FkUsuario == userId).ToListAsync();
            _context.IdiomaUsuarios.RemoveRange(existing);

            // add new in order
            foreach (var id in languageIds)
            {
                _context.IdiomaUsuarios.Add(new IdiomaUsuario { FkUsuario = userId, FkIdioma = id });
            }

            await _context.SaveChangesAsync();
        }
    }
}
