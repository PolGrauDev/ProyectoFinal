using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels.RecetaViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.Controllers
{
    public class RecetaController : Controller
    {
        private readonly RecetaDAL _recetaDAL;
        private readonly PaisDAL _paisDAL;
        private readonly ILogger<RecetaController> _logger; // <--- agregar

        public RecetaController(RecetaDAL recetaDAL, PaisDAL paisDAL, ILogger<RecetaController> logger)
        {
            _recetaDAL = recetaDAL;
            _paisDAL = paisDAL;
            _logger = logger;
        }


        // GET: Receta
        public async Task<IActionResult> Index()
        {
            var recetas = await _recetaDAL.GetRecetasAsync();

            // Mapear de Recetum a RecetaViewModel
            var model = recetas.Select(r => new RecetaViewModel
            {
                IdReceta = r.IdReceta,
                NomReceta = r.NomReceta,
                ResumenIngredientes = r.Ingredientes,  // <- nombre real en la entidad
                DuracionMinutos = r.DuracionMinutos,
                FechaTexto = r.FechaPublicacion.ToString("dd/MM/yyyy"),
                ImagenUrl = r.Imagen,                    // <- nombre real en la entidad
                AutorNombre = r.FkAutorRecetaNavigation.UserName,
                PaisOrigen = r.FkPaisOrigenNavigation.Pais
            }).ToList();

            return View("Receta",model);
        }

        // Alias para que /Receta/Receta funcione
        public IActionResult Receta()
        {
            return RedirectToAction("Index");
        }

        // GET: Receta/DetalleReceta
        public async Task<IActionResult> DetalleReceta(int id)
        {
            var receta = await _recetaDAL.GetRecetaByIdAsync(id);

            if (receta == null)
                return NotFound();

            var model = new DetalleRecetaViewModel
            {
                IdReceta = receta.IdReceta,
                NomReceta = receta.NomReceta,
                ResumenIngredientes = receta.Ingredientes,
                Instrucciones = receta.InstruccionesReceta, // <- ahora existe
                DuracionMinutos = receta.DuracionMinutos,
                FechaTexto = receta.FechaPublicacion.ToString("dd/MM/yyyy"),
                ImagenUrl = receta.Imagen,

                //Ahora Autor
                AutorNombre = receta.FkAutorRecetaNavigation.UserName,

                AutorImagenUrl = string.IsNullOrEmpty(
                     receta.FkAutorRecetaNavigation.FotoPerfil
                        )
                            ? "/img/Avatars/avatar.png"
                                : receta.FkAutorRecetaNavigation.FotoPerfil,

                PaisOrigen = receta.FkPaisOrigenNavigation.Pais
            };

            return View(model);
        }
        // GET: Receta/CrearReceta
        [HttpGet]
        public async Task<IActionResult> CrearReceta()
        {
            var paises = await _paisDAL.GetAllAsync();
            var model = new CrearRecetaViewModel
            {
                PaisesDisponibles = paises.Select(p => new SelectListItem
                {
                    Value = p.IdPais.ToString(),
                    Text = p.Pais
                }).ToList()
            };
            return View(model);
        }

        // POST: Receta/CrearReceta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearReceta(CrearRecetaViewModel model)
        {
            _logger.LogInformation("Entrando en CrearReceta POST");

            // Validar ModelState
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido");
                var paises = await _paisDAL.GetAllAsync();
                model.PaisesDisponibles = paises.Select(p => new SelectListItem
                {
                    Value = p.IdPais.ToString(),
                    Text = p.Pais
                }).ToList();
                return View(model);
            }

            // Validar usuario logueado
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (!idUsuario.HasValue)
            {
                ModelState.AddModelError("", "No hay usuario logueado.");
                return View(model);
            }

            // Guardar imagen

            if (model.ImagenReceta != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/imgRecetas");
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagenReceta.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImagenReceta.CopyTo(fileStream);
                }
                model.ImagenRecetaURL = "/img/imgRecetas/" + uniqueFileName;
            }
            else
            {
                ModelState.AddModelError("", "Error al Cargar la Imagen");
                return View(model);
            }


            // Crear entidad Recetum
            var receta = new Recetum
            {
                NomReceta = model.NomReceta,
                Ingredientes = model.Ingredientes,
                InstruccionesReceta = model.InstruccionesReceta,
                DuracionMinutos = model.DuracionMinutos,
                FkAutorReceta = idUsuario.Value,
                FkPaisOrigen = model.FkPaisOrigen,
                Imagen = model.ImagenRecetaURL,
                FechaPublicacion = DateOnly.FromDateTime(DateTime.Now)
            };

            try
            {
                var resultado = await _recetaDAL.InsertarRecetaAsync(receta);
                Console.WriteLine("✅ Receta publicada con éxito");


                _logger.LogInformation("Resultado InsertarRecetaAsync: {Resultado}", resultado);

                if (!resultado)
                {
                    ModelState.AddModelError("", "No se pudo guardar la receta.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al guardar: {ex.Message}");
                _logger.LogError(ex, "Error al insertar receta");
                return View(model);
            }

            TempData["SuccessMessage"] = "¡Receta guardada exitosamente!";
            return RedirectToAction("Index");
        }
    }
}