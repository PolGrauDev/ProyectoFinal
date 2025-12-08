using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal.Models.ViewModels.ActividadViewModel
{
    public class CrearActividadViewModel
    {
        public Usuario Anfitrion { get; set; }

        [Required(ErrorMessage = "Elegir un Idioma es obligatorio")]
        public List<Idioma> IdiomaActividad { get; set; }

        [Required(ErrorMessage = "Elegir un Nombre es obligatorio")]
        [StringLength(20)]
        [Display(Name = "Nombre de la Actividad")]
        public string NomActividad { get; set; }

        [Required]
        [StringLength(2000)]
        [Display (Name = "Descripción de la Actividad")]
        public string Descripcion { get; set; }

        
        public DateTime FchPublicacion { get; set; }

        [Required(ErrorMessage = "Elegir una Fecha es obligatorio")]
        [Display(Name = "Fecha de la Actividad")]
        public DateOnly FchActividad { get; set; }

        [Required(ErrorMessage = "Elegir una Ubicación es obligatorio")]
        [StringLength(120)]
        [Display(Name = "Ubicación de la Actividad")]
        public string Ubicacion { get; set; }

        [StringLength(60)]
        [Unicode(false)]
        public string Imagen { get; set; }
    }
}
