using System;
using System.Collections.Generic;

namespace ProyectoFinal.Models.ViewModels
{
    public class PerfilUsuarioViewModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;

        // Imagen de perfil (o Rajesh.webp si no hay)
        public string ProfileImageUrl { get; set; } = string.Empty;

        // Datos personales
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Nueva propiedad: Sobre mí
        public string AboutMe { get; set; } = string.Empty;

        // Control de propietario
        public bool IsOwner { get; set; }

        // Listas simples
        public List<string> Languages { get; set; } = new();
        public List<string> Interests { get; set; } = new();

        // Colecciones detalladas
        public List<CommentViewModel> Comments { get; set; } = new();
        public List<ActivityLinkViewModel> Activities { get; set; } = new();
        public List<RecipeLinkViewModel> Recipes { get; set; } = new();

        // Insignias: cada nombre aparece una sola vez con su nivel máximo
        public List<BadgeViewModel> Badges { get; set; } = new();
    }

    // Sub‑ViewModels para colecciones
    public class CommentViewModel
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int Likes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ActivityLinkViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }

    public class RecipeLinkViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
    }

    public class BadgeViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
    }
}