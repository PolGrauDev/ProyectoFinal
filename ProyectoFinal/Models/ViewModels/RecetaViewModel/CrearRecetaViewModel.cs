using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ProyectoFinal.Models.ViewModels.RecetaViewModel
{
    public class CrearRecetaViewModel
    {
        public int FkAutorReceta { get; set; }

        public int FkPaisOrigen { get; set; }

        public string NomReceta { get; set; } = "";

        public int DuracionMinutos { get; set; }

        public string Ingredientes { get; set; } = "";

        public string InstruccionesReceta { get; set; } = "";

        public IFormFile ImagenReceta { get; set; } = null!;

        [ValidateNever]
        public string ImagenRecetaURL { get; set; } = "";

        public DateTime FechaPublicacion { get; set; }

        [ValidateNever]
        public List<SelectListItem> PaisesDisponibles { get; set; } = new List<SelectListItem>();
    }
}
