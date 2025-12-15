using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal.Models.ViewModels.ChatViewModel
{
    public class ChatViewModel
    {
        public int IdActividad { get; set; }
        public string ActivityName { get; set; } = string.Empty;
        public List<ChatMessageItem> Messages { get; set; } = new();

        [Display(Name = "Mensaje")]
        [StringLength(200, ErrorMessage = "El mensaje no puede superar los 200 caracteres.")]
        public string? NewMessage { get; set; }

        public int CurrentUserId { get; set; }
        public string CurrentUserName { get; set; } = string.Empty;
        public bool IsHost { get; set; }
    }

    public class ChatMessageItem
    {
        public int MessageId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = "/img/Rajesh.webp";
        public DateTime SentAt { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
