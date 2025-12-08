using System.Collections.Generic;
using System.Threading.Tasks;
using ProyectoFinal.Models;

namespace ProyectoFinal.Interfaces
{
    public interface IBadgeRepository
    {
        Task<IEnumerable<Medalla>> GetByUserIdAsync(int userId);
    }
}