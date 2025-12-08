using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly UserDAL _userDal;
        private readonly IntercambioCulturalContext _context;
        private readonly IWebHostEnvironment _env;

        public UsuarioController(UserDAL userDal, IntercambioCulturalContext context, IWebHostEnvironment env)
        {
            _userDal = userDal;
            _context = context;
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

                Countries = _context.Pais
                    .Select(p => new SelectListItem { Value = p.IdPais.ToString(), Text = p.Pais })
                    .ToList(),

                Languages = _context.Idiomas
                    .Select(l => new SelectListItem { Value = l.IdIdioma.ToString(), Text = l.Idioma1 })
                    .ToList(),

                SelectedLanguageIds = _context.IdiomaUsuarios
                    .Where(ui => ui.FkUsuario == id)
                    .Select(ui => ui.FkIdioma)
                    .ToArray()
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
                // Validar edad mínima
                if (model.FchNacim.HasValue)
                {
                    var edad = DateTime.Today.Year - model.FchNacim.Value.Year;
                    if (model.FchNacim.Value.Date > DateTime.Today.AddYears(-edad)) edad--;
                    if (edad < 18)
                        ModelState.AddModelError("FchNacim", "Debes tener al menos 18 años.");
                }

                if (!ModelState.IsValid)
                {
                    model.Countries = _context.Pais
                        .Select(p => new SelectListItem { Value = p.IdPais.ToString(), Text = p.Pais })
                        .ToList();
                    model.Languages = _context.Idiomas
                        .Select(l => new SelectListItem { Value = l.IdIdioma.ToString(), Text = l.Idioma1 })
                        .ToList();
                    return View(model);
                }

                var user = await _userDal.GetUserByIdAsync(model.IdUsuario);
                if (user == null) return NotFound();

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
                    SafeDeleteProfileImage(user.FotoPerfil);
                    user.FotoPerfil = "/img/Rajesh.webp";
                }
                else if (model.ProfileImageFile != null && model.ProfileImageFile.Length > 0)
                {
                    var ext = Path.GetExtension(model.ProfileImageFile.FileName).ToLowerInvariant();
                    var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                    if (!allowed.Contains(ext))
                    {
                        ModelState.AddModelError("ProfileImageFile", "Formato de imagen no permitido.");
                        return View(model);
                    }

                    // Eliminar versiones anteriores con otras extensiones
                    foreach (var aext in allowed)
                    {
                        var candidate = Path.Combine(baseDir, $"{model.IdUsuario}{aext}");
                        SafeDeleteProfileImage($"/img/profile/{model.IdUsuario}{aext}");
                    }

                    // Guardar con nombre completo {IdUsuario}{ext}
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

                // Actualizar idiomas con validación
                var validLanguageIds = _context.Idiomas.Select(i => i.IdIdioma).ToHashSet();
                var existing = _context.IdiomaUsuarios.Where(ui => ui.FkUsuario == model.IdUsuario);
                _context.IdiomaUsuarios.RemoveRange(existing);

                foreach (var idIdioma in model.SelectedLanguageIds)
                {
                    if (validLanguageIds.Contains(idIdioma))
                    {
                        _context.IdiomaUsuarios.Add(new IdiomaUsuario
                        {
                            FkUsuario = model.IdUsuario,
                            FkIdioma = idIdioma
                        });
                    }
                }
                await _context.SaveChangesAsync();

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
                Console.WriteLine(ex);
                ModelState.AddModelError("", "Error al guardar el perfil.");
                return View(model);
            }
        }

        // GET: /Usuario/PerfilUsuario
        public async Task<IActionResult> PerfilUsuario(int id)
        {
            var user = await _userDal.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var vm = new PerfilUsuarioViewModel
            {
                UserId = user.IdUsuario,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Address = "", // Usuario no tiene Dirección en el modelo
                ProfileImageUrl = string.IsNullOrEmpty(user.FotoPerfil) ? "/img/Rajesh.webp" : user.FotoPerfil,
                IsOwner = HttpContext.Session.GetInt32("IdUsuario") == user.IdUsuario,

                Languages = _context.IdiomaUsuarios
                    .Where(ui => ui.FkUsuario == id)
                    .Select(ui => ui.FkIdiomaNavigation.Idioma1)
                    .ToList(),

                Interests = _context.UsuarioInteres
                    .Where(ui => ui.FkUsuario == id)
                    .Select(ui => ui.FkInteresNavigation.NomInteres)
                    .ToList(),

                Comments = _context.Comentarios
                    .Where(c => c.FkUsuario == id)
                    .Select(c => new CommentViewModel
                    {
                        Id = c.IdComentario,
                        Text = c.Comentario1,
                        Likes = c.NumLikes ?? 0,
                        CreatedAt = DateTime.Now
                    })
                    .ToList(),

                Activities = _context.Actividads
                    .Where(a => a.FkAnfitrion == id)
                    .OrderByDescending(a => a.FchActividad)
                    .Select(a => new ActivityLinkViewModel
                    {
                        Id = a.IdActividad,
                        Title = a.NomActividad,
                        Date = a.FchActividad.ToDateTime(TimeOnly.MinValue)
                    })
                    .ToList(),

                Recipes = _context.Receta
                    .Where(r => r.FkAutorReceta == id)
                    .OrderByDescending(r => r.FechaPublicacion)
                    .Select(r => new RecipeLinkViewModel
                    {
                        Id = r.IdReceta,
                        Title = r.NomReceta,
                        PublishedAt = r.FechaPublicacion.ToDateTime(TimeOnly.MinValue)
                    })
                    .ToList(),

                Badges = _context.UsuarioMedallas
                    .Where(um => um.FkUsuario == id)
                    .Select(um => new BadgeViewModel
                    {
                        Name = um.FkMedallaNavigation.NombreMedalla,
                        Level = um.FkMedallaNavigation.NivelMedalla
                    })
                    .ToList()
            };

            return View(vm);
        }
    }
}