using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProyectoFinal.Interfaces;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    /// <summary>
    /// Data Access Layer para operaciones relacionadas con usuarios.
    /// Implementación async, con logging y validación de perfil completo.
    /// </summary>
    public class UserDAL : IUserRepository
    {
        private readonly IntercambioCulturalContext _context;
        private readonly ILogger<UserDAL> _logger;

        public UserDAL(IntercambioCulturalContext context, ILogger<UserDAL> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Obtiene un usuario por su Id.
        /// Devuelve null si no existe.
        /// </summary>
        public Task<Usuario?> GetUserByIdAsync(int idUsuario)
        {
            return _context.Usuarios.FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
        }

        /// <summary>
        /// Obtiene un usuario por su email.
        /// Devuelve null si no existe.
        /// </summary>
        public Task<Usuario?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email no puede estar vacío.", nameof(email));

            return _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        }

        /// <summary>
        /// Comprueba si existe un nombre de usuario.
        /// </summary>
        public Task<bool> UserNameExistsAsync(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("El nombre de usuario no puede estar vacío.", nameof(userName));

            return _context.Usuarios.AnyAsync(u => u.UserName == userName);
        }

        /// <summary>
        /// Comprueba si existe un email.
        /// </summary>
        public Task<bool> EmailExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email no puede estar vacío.", nameof(email));

            return _context.Usuarios.AnyAsync(u => u.Email == email);
        }

        /// <summary>
        /// Crea un nuevo usuario y guarda los cambios en la base de datos.
        /// </summary>
        public async Task CreateUserAsync(Usuario usuario)
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));

            try
            {
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Error de BD al crear usuario. Usuario: {Email}", usuario.Email);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al crear usuario. Usuario: {Email}", usuario.Email);
                throw;
            }
        }

        /// <summary>
        /// Actualiza la información de un usuario existente.
        /// </summary>
        public async Task UpdateUserAsync(Usuario usuario)
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));

            try
            {
                _context.Usuarios.Update(usuario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Error de BD al actualizar usuario. Usuario ID: {Id}", usuario.IdUsuario);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al actualizar usuario. Usuario ID: {Id}", usuario.IdUsuario);
                throw;
            }
        }

        /// <summary>
        /// Verifica si un perfil de usuario está completo.
        /// Campos críticos: Email, FchNacim, FkPaisOrigen, FkPaisResidencia.
        /// </summary>
        public Task<bool> IsProfileCompleteAsync(int idUsuario)
        {
            return _context.Usuarios
                .Where(u => u.IdUsuario == idUsuario)
                .Select(u => (u.Email != null &&
                              u.FchNacim != null &&
                              u.FkPaisOrigen != null &&
                              u.FkPaisResidencia != null))
                .FirstOrDefaultAsync();
        }

        // Implementación de IUserRepository
        public Task<Usuario?> GetByIdAsync(int id)
        {
            return GetUserByIdAsync(id);
        }
    }
}