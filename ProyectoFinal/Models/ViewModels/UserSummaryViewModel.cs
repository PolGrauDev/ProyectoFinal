namespace ProyectoFinal.Models.ViewModels
{
    /// <summary>
    /// ViewModel para representar un resumen del usuario en las vistas.
    /// </summary>
    public class UserSummaryViewModel
    {
        /// <summary>
        /// Identificador único del usuario.
        /// </summary>
        public int IdUsuario { get; set; }

        /// <summary>
        /// Nombre de usuario (puede ser null si no está definido).
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// Email del usuario (puede ser null si no está definido).
        /// </summary>
        public string? Email { get; set; }
    }
}