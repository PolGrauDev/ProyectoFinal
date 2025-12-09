using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class IdiomaDAL
    {
        private readonly IntercambioCulturalContext _context;

        public IdiomaDAL(IntercambioCulturalContext context)
        {
            _context = context;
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
    }
}
