using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal.Models.ViewModels.ActividadViewModel
{
    public class DetalleActividadViewModel
    {
        public Actividad actividadVM { get; set; }

        public Idioma IdiomaVM { get; set; }

        public Usuario AnfitrionVM { get; set; }

        //public List<Usuario> ParticipantesActividad { get; set; }

        public List<ActividadUsuario> ParticipantesActividad { get; set; }

    }
}
