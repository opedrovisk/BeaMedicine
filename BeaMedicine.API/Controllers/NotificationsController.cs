using BeaMedicine.Domain.Entities;
using BeaMedicine.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeaMedicine.API.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotificationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/notifications
        [HttpGet]
        public async Task<IActionResult> GetMine()
        {
            var userId = await ResolveUserIdAsync();
            if (userId is null) return Unauthorized();

            var unread = await _context.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

            var items = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAtUtc)
                .Take(20)
                .Select(n => new { n.Id, n.Title, n.Message, n.CreatedAtUtc, n.IsRead })
                .ToListAsync();

            return Ok(new { unread, items });
        }

        // POST api/notifications/read-all
        [HttpPost("read-all")]
        public async Task<IActionResult> ReadAll()
        {
            var userId = await ResolveUserIdAsync();
            if (userId is null) return Unauthorized();

            await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

            return NoContent();
        }

        private async Task<Guid?> ResolveUserIdAsync()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (identityUserId is null) return null;

            return await _context.Set<User>()
                .Where(u => u.IdentityUserId == identityUserId)
                .Select(u => (Guid?)u.Id)
                .FirstOrDefaultAsync();
        }
    }
}
