using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;   // <-- necesario para IFormFile
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoFinal.Models; // Agregado para acceder al modelo Intere

namespace ProyectoFinal.Models.ViewModels
{
    public class ModificarPerfilViewModel
    {
        public int IdUsuario { get; set; }
        public string UserName { get; set; } = string.Empty;

        public string? Email { get; set; }
        public DateTime? FchNacim { get; set; }

        public int? FkPaisOrigen { get; set; }
        public int? FkPaisResidencia { get; set; }

        public string? SobreMi { get; set; }

        // Usado para mostrar la imagen actual
        public string? ProfileImageUrl { get; set; }

        // NUEVO: archivo subido desde el formulario
        public IFormFile? ProfileImageFile { get; set; }

        // NUEVO: flag para borrar imagen y volver a Rajesh.webp
        public bool RemoveProfileImage { get; set; }

        public bool JustVisiting { get; set; }

        public List<SelectListItem> Countries { get; set; } = new();
        public List<SelectListItem> Languages { get; set; } = new();
        public int[] SelectedLanguageIds { get; set; } = Array.Empty<int>();

        // NUEVO: Lista de intereses disponibles
        public List<Intere> Intereses { get; set; } = new();

        // NUEVO: IDs de los intereses seleccionados
        public List<int> SelectedInteresIds { get; set; } = new();
    }
}