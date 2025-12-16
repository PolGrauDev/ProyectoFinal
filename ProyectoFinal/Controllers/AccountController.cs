using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace ProyectoFinal.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserDAL _userDal;
        private readonly ILogger<AccountController> _logger;

        public AccountController(UserDAL userDal, ILogger<AccountController> logger)
        {
            _userDal = userDal;
            _logger = logger;
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Correo) || string.IsNullOrWhiteSpace(model.Password))
                return BadRequest("Datos de login incompletos");

            var user = await _userDal.GetUserByEmailAsync(model.Correo);
            if (user == null)
                return BadRequest("Usuario no encontrado");

            // Validar contraseña con hash + salt
            if (!VerifyPassword(model.Password, user.PasswordHash, user.PasswordSalt))
                return BadRequest("Combinación email/contraseña inválida");

            var isComplete = await _userDal.IsProfileCompleteAsync(user.IdUsuario);

            HttpContext.Session.SetInt32("IdUsuario", user.IdUsuario);
            HttpContext.Session.SetString("UserName", user.UserName ?? "Usuario");
            HttpContext.Session.SetString("UserEmail", user.Email ?? "");
            HttpContext.Session.SetString("ProfileComplete", isComplete ? "true" : "false");
            HttpContext.Session.SetString("Controls", isComplete ? "true" : "blocked");

            // 🔧 Guardar imagen de perfil en sesión
            var perfil = await _userDal.GetPerfilUsuarioAsync(user.IdUsuario, user.IdUsuario);
            if (perfil != null)
            {
                HttpContext.Session.SetString("ProfileImageUrl", perfil.ProfileImageUrl);
            }
            else
            {
                HttpContext.Session.SetString("ProfileImageUrl", "/img/Rajesh.webp");
            }

            // Devuelve JSON para que login-register.js decida redirección
            return Json(new { profileComplete = isComplete, id = user.IdUsuario });
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.UserName) ||
                string.IsNullOrWhiteSpace(model.Correo) || string.IsNullOrWhiteSpace(model.Password))
                return BadRequest("Datos de registro incompletos");

            try
            {
                _logger.LogInformation("Intentando registrar usuario: {UserName}, Email: {Email}", model.UserName, model.Correo);

                if (await _userDal.UserNameExistsAsync(model.UserName))
                {
                    _logger.LogWarning("El nombre de usuario ya existe: {UserName}", model.UserName);
                    return BadRequest("Error en el registro. Intenta nuevamente.");
                }

                if (await _userDal.EmailExistsAsync(model.Correo))
                {
                    _logger.LogWarning("El correo ya está registrado: {Email}", model.Correo);
                    return BadRequest("Error en el registro. Intenta nuevamente.");
                }

                // Generar hash + salt (SHA256 + salt de 128 bits)
                CreatePasswordHash(model.Password, out byte[] hash, out byte[] salt);

                var usuario = new Usuario
                {
                    UserName = model.UserName,
                    Email = model.Correo,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    FchCreacion = System.DateTime.Now
                };

                await _userDal.CreateUserAsync(usuario);

                var isComplete = await _userDal.IsProfileCompleteAsync(usuario.IdUsuario);

                HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
                HttpContext.Session.SetString("UserName", usuario.UserName ?? "Usuario");
                HttpContext.Session.SetString("UserEmail", usuario.Email ?? "");
                HttpContext.Session.SetString("ProfileComplete", isComplete ? "true" : "false");
                HttpContext.Session.SetString("Controls", isComplete ? "true" : "blocked");

                // 🔧 Guardar imagen de perfil en sesión
                var perfil = await _userDal.GetPerfilUsuarioAsync(usuario.IdUsuario, usuario.IdUsuario);
                if (perfil != null)
                {
                    HttpContext.Session.SetString("ProfileImageUrl", perfil.ProfileImageUrl);
                }
                else
                {
                    HttpContext.Session.SetString("ProfileImageUrl", "/img/Rajesh.webp");
                }

                return Json(new { profileComplete = isComplete, id = usuario.IdUsuario });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Error de operación inválida durante el registro: {Message}", ex.Message);
                return BadRequest("Error en el registro. Intenta nuevamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado durante el registro.");
                return StatusCode(500, "Error interno del servidor.");
            }
        }

        // Helpers para hash de contraseña
        private static void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
        {
            // Generar salt de 128 bits (16 bytes)
            salt = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);

            // Calcular hash SHA256 con el salt como clave de HMAC
            using var hmac = new HMACSHA256(salt);
            hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        private static bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
        {
            using var hmac = new HMACSHA256(storedSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return computedHash.SequenceEqual(storedHash);
        }
    }
}