using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserDAL _userDal;

        public HomeController(UserDAL userDal)
        {
            _userDal = userDal;
        }

        // GET: /Home/Index
        public IActionResult Index()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario.HasValue)
            {
                // Si el usuario está logueado, redirigir a Actividad/Index
                return RedirectToAction("Index", "Actividad");
            }

            // Vista de login/registro
            return View();
        }

        // POST: /Home/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }


        public void RestaurarPasswords()
        {
            List<Usuario> todosUsuarios = _userDal.GetAllUsers().ToList();

            foreach (var user in todosUsuarios)
            {
                CreatePasswordHash("Sql#123456789", out byte[] hash, out byte[] salt);


                _userDal.ActualizarContraseña(user, hash, salt);
            }
        }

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
    }
}