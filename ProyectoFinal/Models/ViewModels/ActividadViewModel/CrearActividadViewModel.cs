using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal.Models.ViewModels.ActividadViewModel
{
    public class CrearActividadViewModel
    {
        public int FkAnfitrion { get; set; }
        
        public List<Intere>? InteresesDisponibles { get; set; }

        [Required(ErrorMessage = "Debes Elegir una Categoria")]
        public int FkInteres { get; set; }

        public List<Idioma>? IdiomasDisponibles { get; set; }

        [Required(ErrorMessage = "Elegir un Idioma es obligatorio")]
        public int FkIdioma { get; set; }

        [Required(ErrorMessage = "Elegir un Nombre es obligatorio")]
        [StringLength(20)]
        [Display(Name = "Nombre de la Actividad")]
        public string NomActividad { get; set; } = "";

        [Required]
        [StringLength(2000)]
        [Display (Name = "Descripción de la Actividad")]
        public string Descripcion { get; set; } = "";

        [Required(ErrorMessage = "Añadir una Duración es obligatorio")]
        [Display(Name = "Duración en Minutos")]
        public int DuracionMins { get; set; }

        [Required(ErrorMessage = "Añadir un Número Máximo de Participantes es obligatorio")]
        [Display(Name = "Número máximo de participantes")]
        public int MaxParticipantes { get; set; }

        public DateTime FchPublicacion { get; set; }

        [Required(ErrorMessage = "Elegir una Fecha es obligatorio")]
        public DateOnly FchActividad { get; set; }

        [Required(ErrorMessage = "Elegir una Ubicación es obligatorio")]
        [StringLength(120)]
        [Display(Name = "Ubicación de la Actividad")]
        public string Ubicacion { get; set; } = "";

        [StringLength(200)]
        public string? ImagenActividadURL { get; set; }

        [Required(ErrorMessage = "La Imagen es obligatoria")]
        [Display(Name = "Imagen Actividad")]
        public IFormFile ImagenActividad { get; set; } = null!;
    }
}
