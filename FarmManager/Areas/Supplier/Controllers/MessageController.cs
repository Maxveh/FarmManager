using FarmManager.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FarmManager.Areas.Supplier.Controllers
{
    [Area("Supplier")]

    public class MessageController : Controller
    {
        private readonly IMessageService _messageService;
        private readonly UserManager<IdentityUser> _userManager;

        public MessageController(IMessageService messageService, UserManager<IdentityUser> userManager)
        {
            _messageService = messageService;
            _userManager = userManager;
        }

        //public async Task<IActionResult> Index()
        //{
        //    var userId = _userManager.GetUserId(User);
        //    var messages = await _messageService.GetMessagesForUser(userId);
        //    return View(messages);
        //}
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var messages = await _messageService.GetMessagesForUser(userId);
            return View(messages);  // This is returning a List<Message>
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _messageService.MarkMessageAsRead(id);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var message = await _messageService.GetMessageById(id);
            if (message == null)
            {
                return NotFound();
            }
            return View(message);
        }
    }
}
