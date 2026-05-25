using FutureAcademy.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FutureAcademy.Controllers
{
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly AppDbContext _context;
        public NotificationController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var notifs = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedDate)
                .Take(15)
                .Select(n => new { n.Id, n.Title, n.Message, n.Type, n.Link, n.IsRead, n.CreatedDate })
                .ToListAsync();
            return Json(notifs);
        }

        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var count = await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
            return Json(count);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var n = await _context.Notifications.FindAsync(id);
            if (n != null) { n.IsRead = true; await _context.SaveChangesAsync(); }
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var list = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
            foreach (var n in list) n.IsRead = true;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}