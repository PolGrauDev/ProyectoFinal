using ProyectoFinal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace ProyectoFinal.Controllers
{
    public class AccountController : Controller
    {
        private readonly IntercambioCulturalContext _context;

        public AccountController(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // =========================
        // Registro
        // =========================
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            // Validaciones de entrada
            if (string.IsNullOrWhiteSpace(dto.UserName) || dto.UserName.Contains(' '))
                return BadRequest("El nombre de usuario es obligatorio y no puede contener espacios");

            if (string.IsNullOrWhiteSpace(dto.Correo))
                return BadRequest("El correo es obligatorio");

            if (!IsValidEmail(dto.Correo))
                return BadRequest("Formato de correo inválido");

            if (!IsValidPassword(dto.Password))
                return BadRequest("La contraseña debe tener entre 9 y 32 caracteres, con mayúscula, minúscula y símbolo");

            // Unicidad en BD
            if (await _context.Usuarios.AnyAsync(u => u.UserName == dto.UserName))
                return BadRequest("El nombre de usuario ya está registrado");

            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Correo))
                return BadRequest("El correo ya está registrado");

            // Generar sal de 128 bits
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            // Hash SHA-256 (password + salt)
            byte[] passwordBytes = Encoding.UTF8.GetBytes(dto.Password);
            byte[] combined = new byte[passwordBytes.Length + salt.Length];
            Buffer.BlockCopy(passwordBytes, 0, combined, 0, passwordBytes.Length);
            Buffer.BlockCopy(salt, 0, combined, passwordBytes.Length, salt.Length);

            byte[] hash;
            using (var sha256 = SHA256.Create())
                hash = sha256.ComputeHash(combined);

            var newUser = new Usuario
            {
                UserName = dto.UserName,
                Email = dto.Correo,
                PasswordHash = hash,
                PasswordSalt = salt,
                FchCreacion = DateTime.UtcNow
            };

            _context.Usuarios.Add(newUser);
            await _context.SaveChangesAsync();

            // Sesión
            HttpContext.Session.SetInt32("IdUsuario", newUser.IdUsuario);
            HttpContext.Session.SetString("Controls", "false");

            return Ok();
        }

        // =========================
        // Login
        // =========================
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Correo) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Faltan datos de login");

            var user = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == dto.Correo);

            if (user == null)
                return BadRequest("Correo no registrado");

            // Recalcular hash
            byte[] passwordBytes = Encoding.UTF8.GetBytes(dto.Password);
            byte[] combined = new byte[passwordBytes.Length + user.PasswordSalt.Length];
            Buffer.BlockCopy(passwordBytes, 0, combined, 0, passwordBytes.Length);
            Buffer.BlockCopy(user.PasswordSalt, 0, combined, passwordBytes.Length, user.PasswordSalt.Length);

            byte[] hash;
            using (var sha256 = SHA256.Create())
                hash = sha256.ComputeHash(combined);

            if (!hash.SequenceEqual(user.PasswordHash))
                return BadRequest("Combinación email/contraseña inválida");

            HttpContext.Session.SetInt32("IdUsuario", user.IdUsuario);
            HttpContext.Session.SetString("Controls", "false");

            return Ok();
        }

        // =========================
        // Utilidades privadas
        // =========================
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch { return false; }
        }

        private bool IsValidPassword(string password)
        {
            // 9-32 chars, al menos una mayúscula, una minúscula y un símbolo
            var re = new System.Text.RegularExpressions.Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[^A-Za-z0-9]).{9,32}$");
            return re.IsMatch(password ?? string.Empty);
        }
    }

    // DTOs
    public class RegisterDto
    {
        public string UserName { get; set; }
        public string Correo { get; set; }
        public string Password { get; set; }
    }

    public class LoginDto
    {
        public string Correo { get; set; }
        public string Password { get; set; }
    }
}