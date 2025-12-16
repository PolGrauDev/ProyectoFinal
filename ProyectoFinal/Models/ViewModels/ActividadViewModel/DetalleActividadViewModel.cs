using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal.Models.ViewModels.ActividadViewModel
{
    public class DetalleActividadViewModel
    {
        public Actividad actividadVM { get; set; } = new Actividad();

        public Idioma IdiomaVM { get; set; } = new Idioma();

        public Usuario AnfitrionVM { get; set; } = new Usuario();

        public List<ActividadUsuario> ParticipantesActividad { get; set; } = new List<ActividadUsuario>();

        public List<ActividadUsuario> ParticipantesActividad { get; set; }

    }
}
