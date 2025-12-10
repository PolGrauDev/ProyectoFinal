using System.Collections.Generic;
using System.Threading.Tasks;
using ProyectoFinal.Models;

namespace ProyectoFinal.Interfaces
{
    public interface IActivityRepository
    {
        Task<IEnumerable<Actividad>> GetByHostIdAsync(int hostId);
    }
}