using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;

namespace ProyectoFinal.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly UserDAL _userDal;
        private readonly IWebHostEnvironment _env;

        public UsuarioController(UserDAL userDal, IWebHostEnvironment env)
        {
            _userDal = userDal;
            _env = env;
        }

        private void SafeDeleteProfileImage(string? relativeUrl)
        {
            if (string.IsNullOrWhiteSpace(relativeUrl)) return;
            var trimmed = relativeUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
            var fullPath = Path.Combine(_env.WebRootPath, trimmed);

            try
            {
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SafeDeleteProfileImage error: {ex.Message}");
            }
        }

        // GET: /Usuario/ModificarPerfil
        public async Task<IActionResult> ModificarPerfil(int id)
        {
            var user = await _userDal.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var sessionUserName = HttpContext.Session.GetString("UserName");
            var isLoggedIn = HttpContext.Session.GetInt32("IdUsuario") != null;

            // Validación: el usuario en sesión debe coincidir con el del modelo
            if (!isLoggedIn || user.UserName != sessionUserName)
            {
                return RedirectToAction("Main", "Home");
            }

            var vm = new ModificarPerfilViewModel
            {
                IdUsuario = user.IdUsuario,
                UserName = user.UserName,
                Email = user.Email,
                FchNacim = user.FchNacim?.ToDateTime(TimeOnly.MinValue),
                FkPaisOrigen = user.FkPaisOrigen,
                FkPaisResidencia = user.FkPaisResidencia,
                SobreMi = user.SobreMi,
                ProfileImageUrl = string.IsNullOrEmpty(user.FotoPerfil) ? "/img/Rajesh.webp" : user.FotoPerfil,
                JustVisiting = true,
                Countries = await _userDal.GetCountriesAsync(),
                Languages = await _userDal.GetLanguagesAsync(),
                SelectedLanguageIds = await _userDal.GetUserLanguageIdsAsync(id)
            };

            return View(vm);
        }

        // POST: /Usuario/ModificarPerfil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModificarPerfil(ModificarPerfilViewModel model)
        {
            try
            {
                // Log para depuración
                Console.WriteLine("--- Inicio de ModificarPerfil ---");
                Console.WriteLine($"RemoveProfileImage: {model.RemoveProfileImage}");
                Console.WriteLine($"ProfileImageFile: {model.ProfileImageFile?.FileName}");

                var sessionUserName = HttpContext.Session.GetString("UserName");
                var isLoggedIn = HttpContext.Session.GetInt32("IdUsuario") != null;

                // Validación: el usuario en sesión debe coincidir con el del modelo
                if (!isLoggedIn || model.UserName != sessionUserName)
                {
                    Console.WriteLine("Usuario no autorizado o sesión no válida.");
                    return RedirectToAction("Main", "Home");
                }

                // Validar edad mínima
                if (model.FchNacim.HasValue)
                {
                    var edad = DateTime.Today.Year - model.FchNacim.Value.Year;
                    if (model.FchNacim.Value.Date > DateTime.Today.AddYears(-edad)) edad--;
                    if (edad < 18)
                    {
                        Console.WriteLine("Error: Usuario menor de edad.");
                        ModelState.AddModelError("FchNacim", "Debes tener al menos 18 años.");
                    }
                }

                if (!ModelState.IsValid)
                {
                    Console.WriteLine("Errores de validación en el modelo:");
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                    }

                    model.Countries = await _userDal.GetCountriesAsync();
                    model.Languages = await _userDal.GetLanguagesAsync();
                    return View(model);
                }

                var user = await _userDal.GetUserByIdAsync(model.IdUsuario);
                if (user == null)
                {
                    Console.WriteLine("Usuario no encontrado.");
                    return NotFound();
                }

                user.Email = model.Email;
                user.FchNacim = model.FchNacim.HasValue ? DateOnly.FromDateTime(model.FchNacim.Value) : null;
                user.FkPaisOrigen = model.FkPaisOrigen;
                user.FkPaisResidencia = model.FkPaisResidencia;
                user.SobreMi = model.SobreMi;

                // Imagen de perfil
                var baseDir = Path.Combine(_env.WebRootPath, "img", "profile");
                Directory.CreateDirectory(baseDir);

                if (model.RemoveProfileImage)
                {
                    Console.WriteLine("Eliminando imagen de perfil.");
                    SafeDeleteProfileImage(user.FotoPerfil);
                    user.FotoPerfil = "/img/Rajesh.webp";
                }
                else if (model.ProfileImageFile != null && model.ProfileImageFile.Length > 0)
                {
                    var ext = Path.GetExtension(model.ProfileImageFile.FileName).ToLowerInvariant();
                    var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                    if (!allowed.Contains(ext))
                    {
                        Console.WriteLine("Formato de imagen no permitido.");
                        ModelState.AddModelError("ProfileImageFile", "Formato de imagen no permitido.");
                        return View(model);
                    }

                    foreach (var aext in allowed)
                    {
                        SafeDeleteProfileImage($"/img/profile/{model.IdUsuario}{aext}");
                    }

                    var fileName = $"{model.IdUsuario}{ext}";
                    var savePath = Path.Combine(baseDir, fileName);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await model.ProfileImageFile.CopyToAsync(stream);
                    }

                    user.FotoPerfil = $"/img/profile/{fileName}";
                }
                else
                {
                    if (string.IsNullOrEmpty(user.FotoPerfil))
                        user.FotoPerfil = "/img/Rajesh.webp";
                }

                await _userDal.UpdateUserAsync(user);
                await _userDal.UpdateUserLanguagesAsync(model.IdUsuario, model.SelectedLanguageIds);

                var complete = await _userDal.IsProfileCompleteAsync(model.IdUsuario);
                HttpContext.Session.SetString("ProfileComplete", complete ? "true" : "false");
                HttpContext.Session.SetString("Controls", complete ? "true" : "blocked");
                HttpContext.Session.SetString("ProfileImageUrl", user.FotoPerfil ?? "/img/Rajesh.webp");

                if (!model.JustVisiting)
                    return RedirectToAction("Main", "Home");

                return RedirectToAction("PerfilUsuario", new { id = model.IdUsuario });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ModificarPerfil: {ex.Message}");
                ModelState.AddModelError("", "Error al guardar el perfil.");
                return View(model);
            }
        }

        // GET: /Usuario/PerfilUsuario
        public async Task<IActionResult> PerfilUsuario(int id)
        {
            var vm = await _userDal.GetPerfilUsuarioAsync(id, HttpContext.Session.GetInt32("IdUsuario"));
            if (vm == null) return NotFound();

            return View(vm);
        }
    }
}
