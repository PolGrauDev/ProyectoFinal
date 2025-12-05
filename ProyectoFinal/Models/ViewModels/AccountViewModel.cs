using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal.Models.ViewModels
{
    /// <summary>
    /// ViewModel que agrupa modelos de cuenta (registro y login) para las vistas/acciones.
    /// </summary>
    public class AccountViewModel
    {
        public required RegisterViewModel Register { get; set; }
        public required LoginViewModel Login { get; set; }
    }

    /// <summary>
    /// Datos para el registro de un usuario.
    /// Contiene validaciones coherentes con la BD y con la lógica del controlador.
    /// </summary>
    public class RegisterViewModel
    {
        [Required]
        [StringLength(20, ErrorMessage = "El nombre de usuario debe tener como máximo 20 caracteres.")]
        [RegularExpression(@"^\S+$", ErrorMessage = "El nombre de usuario no puede contener espacios.")]
        public required string UserName { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public required string Correo { get; set; }

        [Required]
        [StringLength(32, MinimumLength = 9, ErrorMessage = "La contraseña debe tener entre 9 y 32 caracteres")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[^A-Za-z0-9]).{9,32}$", ErrorMessage = "La contraseña debe contener mayúscula, minúscula y un símbolo.")]
        public required string Password { get; set; }
    }

    /// <summary>
    /// Datos para el login.
    /// </summary>
    public class LoginViewModel
    {
        [Required]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public required string Correo { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
