namespace ProyectoFinal.Models.ViewModels.RecetaViewModel
{
    public class DetalleRecetaViewModel
    {
        public int IdReceta { get; set; }
        public string NomReceta { get; set; } = "";
        public string ResumenIngredientes { get; set; } = "";
        public string Instrucciones { get; set; } = ""; 
        public int DuracionMinutos { get; set; }
        public string FechaTexto { get; set; } = "";
        public string ImagenUrl { get; set; } = "";
        public string AutorNombre { get; set; } = "";
        public string AutorImagenUrl { get; set; } = "";

        public string PaisOrigen { get; set; } = "";
    }
}
