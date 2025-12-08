using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;
using System.Threading.Tasks;

namespace ProyectoFinal.DAL
{
    /// <summary>
    /// Data Access Layer para operaciones relacionadas con usuarios.
    /// Ahora usa DI para recibir el DbContext y ofrece métodos async.
    /// </summary>
    public class UserDAL
    {
        private readonly IntercambioCulturalContext _context;

        public UserDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        public UserDAL() { }

        public List<Usuario> GetParticipantesActividad(int idActividad)
        {
            try
            {
                List<ActividadUsuario> AU = _context.ActividadUsuarios.Where(acu => acu.FkActividad == idActividad).ToList();

                List<Usuario> participantes = new List<Usuario>();

                foreach (var au in AU)
                {
                    participantes = _context.Usuarios.Where(u => u.IdUsuario == au.FkUsuario).ToList();
                }

                return participantes;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Usuario GetUserByID(int id)
        {
            try
            { 
                Usuario usuario = _context.Usuarios.Where(u => u.IdUsuario == id).FirstOrDefault();

                return usuario;
            }
            catch 
            {
                return null;
            }
        }

        public Task<Usuario?>? GetUserByIdAsync(int idUsuario)
        {
            try
            {
                return _context.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
            }
            catch
            {
                return null;
            }
        }

        public Task<Usuario?>? GetUserByEmailAsync(string email)
        {
            try
            {
                return _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);
            }
            catch
            {
                return null;
            }


        }

        public Task<bool>? UserNameExistsAsync(string userName)
        {
            try
            {
                return _context.Usuarios.AnyAsync(u => u.UserName == userName);
            }
            catch
            {
                return null;
            }
        }

        public Task<bool>? EmailExistsAsync(string email)
        {
            try
            {
                return _context.Usuarios.AnyAsync(u => u.Email == email);
            }
            catch
            {
                return null;
            }
        }

        public async Task CreateUserAsync(Usuario usuario)
        {
            try
            {
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
            }
            catch { }
        }
    }
}