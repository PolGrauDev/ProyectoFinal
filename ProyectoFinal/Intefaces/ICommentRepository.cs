using System.Collections.Generic;
using System.Threading.Tasks;
using ProyectoFinal.Models;

namespace ProyectoFinal.Interfaces
{
    public interface ICommentRepository
    {
        Task<IEnumerable<Comentario>> GetByUserIdAsync(int userId);
    }
}