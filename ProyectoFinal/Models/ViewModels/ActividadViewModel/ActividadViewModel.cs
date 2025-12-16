namespace ProyectoFinal.Models.ViewModels.ActividadViewModel
{
    public class ActividadViewModel
    {
        public int IdActividad { get; set; }
        public string NomActividad { get; set; } = "";
        public string Resumen { get; set; } = "";
        public string FechaTexto { get; set; } = "";
        public string Ubicacion { get; set; } = "";
        public string ImagenUrl { get; set; } = "";
        public string AnfitrionNombre { get; set; } = "";
        public string IdiomaNombre { get; set; } = "";
        public int ParticipantsCount { get; set; }
        public bool IsUserJoined { get; set; }

        //public Actividad Activity { get; set; }

        //public List<Intere> Intereses { get; set; }
    }
}
