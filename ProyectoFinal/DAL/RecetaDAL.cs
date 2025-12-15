using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.DAL
{
    public class RecetaDAL
    {
        private readonly IntercambioCulturalContext _context;

        public RecetaDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // ============================================================
        // 1. OBTENER TODAS LAS RECETAS (CON RELACIONES)
        // ============================================================
        public async Task<List<Recetum>> GetRecetasAsync()
        {
            return await _context.Receta
                .Include(r => r.FkAutorRecetaNavigation)
                .Include(r => r.FkPaisOrigenNavigation)
                .AsNoTracking()
                .OrderByDescending(r => r.FechaPublicacion)
                .ToListAsync();
        }

        // ============================================================
        // 2. OBTENER UNA RECETA POR ID
        // ============================================================
        public async Task<Recetum?> GetRecetaByIdAsync(int id)
        {
            return await _context.Receta
                .Include(r => r.FkAutorRecetaNavigation)
                .Include(r => r.FkPaisOrigenNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.IdReceta == id);
        }


        // ============================================================
        // 3. OBTENER RECETAS DEL AUTOR (FKAutorReceta)
        // ============================================================
        public async Task<IEnumerable<Recetum>> GetByAuthorIdAsync(int authorId)
        {
            return await _context.Receta
                .Where(r => r.FkAutorReceta == authorId)
                .OrderByDescending(r => r.FechaPublicacion)
                .ToListAsync();
        }

        // ============================================================
        // 4. INSERTAR UNA RECETA
        // ============================================================
        public async Task<bool> InsertarRecetaAsync(Recetum receta)
        {
            try
            {
                _context.Receta.Add(receta);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ============================================================
        // 5. COMPROBAR SI EXISTE UNA RECETA (nombre + país)
        // ============================================================
        public bool RecetaExists(string nombreReceta, int paisOrigen)
        {
            try
            {
                return _context.Receta.Any(r =>
                    r.NomReceta == nombreReceta &&
                    r.FkPaisOrigen == paisOrigen
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al verificar existencia de receta: " + ex.Message);
                return false;
            }
        }
    }
}
