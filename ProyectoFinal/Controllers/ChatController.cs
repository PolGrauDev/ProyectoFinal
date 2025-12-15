using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels.ChatViewModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinal.Controllers
{
    public class ChatController : Controller
    {
        private readonly MensajeDAL _mensajeDal;

        public ChatController(MensajeDAL mensajeDal)
        {
            _mensajeDal = mensajeDal;
        }

        [HttpGet]
        public async Task<IActionResult> Chat(int idActividad)
        {
            var sessionUserId = HttpContext.Session.GetInt32("IdUsuario");
            if (sessionUserId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!await _mensajeDal.ActivityExistsAsync(idActividad))
            {
                return NotFound();
            }

            if (!await _mensajeDal.UserHasAccessAsync(idActividad, sessionUserId.Value))
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var vm = await BuildChatViewModelAsync(idActividad, sessionUserId.Value);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Chat(ChatViewModel model)
        {
            var sessionUserId = HttpContext.Session.GetInt32("IdUsuario");
            if (sessionUserId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!await _mensajeDal.ActivityExistsAsync(model.IdActividad))
            {
                return NotFound();
            }

            if (!await _mensajeDal.UserHasAccessAsync(model.IdActividad, sessionUserId.Value))
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            if (string.IsNullOrWhiteSpace(model.NewMessage))
            {
                ModelState.AddModelError(nameof(model.NewMessage), "Escribe un mensaje antes de enviarlo.");
            }

            if (!ModelState.IsValid)
            {
                var invalidVm = await BuildChatViewModelAsync(model.IdActividad, sessionUserId.Value);
                invalidVm.NewMessage = model.NewMessage;
                return View(invalidVm);
            }

            var trimmed = model.NewMessage!.Trim();
            if (trimmed.Length > 200)
            {
                trimmed = trimmed.Substring(0, 200);
            }

            var message = new Mensaje
            {
                FkActividad = model.IdActividad,
                FkUsuario = sessionUserId.Value,
                FechaMensaje = DateTime.Now,
                Mensaje1 = trimmed
            };

            await _mensajeDal.AddMessageAsync(message);

            return RedirectToAction(nameof(Chat), new { idActividad = model.IdActividad });
        }

        private async Task<ChatViewModel> BuildChatViewModelAsync(int idActividad, int currentUserId)
        {
            var messages = await _mensajeDal.GetMessagesAsync(idActividad);
            var activityName = await _mensajeDal.GetActivityNameAsync(idActividad) ?? "Actividad";
            var isHost = await _mensajeDal.IsHostAsync(idActividad, currentUserId);

            return new ChatViewModel
            {
                IdActividad = idActividad,
                ActivityName = activityName,
                CurrentUserId = currentUserId,
                CurrentUserName = HttpContext.Session.GetString("UserName") ?? string.Empty,
                IsHost = isHost,
                Messages = messages.Select(m => new ChatMessageItem
                {
                    MessageId = m.IdMensaje,
                    UserId = m.FkUsuario,
                    UserName = m.FkUsuarioNavigation?.UserName ?? "Participante",
                    AvatarUrl = string.IsNullOrEmpty(m.FkUsuarioNavigation?.FotoPerfil) ? "/img/Rajesh.webp" : m.FkUsuarioNavigation.FotoPerfil,
                    SentAt = m.FechaMensaje,
                    Content = m.Mensaje1
                }).ToList()
            };
        }
    }
}
