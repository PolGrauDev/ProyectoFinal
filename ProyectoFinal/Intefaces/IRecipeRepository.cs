using System.Collections.Generic;
using System.Threading.Tasks;
using ProyectoFinal.Models;

namespace ProyectoFinal.Interfaces
{
    public interface IRecipeRepository
    {
        Task<IEnumerable<Recetum>> GetByAuthorIdAsync(int authorId);
    }
}