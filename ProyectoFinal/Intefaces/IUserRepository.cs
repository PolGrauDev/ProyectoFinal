using System.Threading.Tasks;
using ProyectoFinal.Models;

namespace ProyectoFinal.Interfaces
{
    public interface IUserRepository
    {
        Task<Usuario?> GetByIdAsync(int id);
    }
}