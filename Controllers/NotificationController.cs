using Microsoft.AspNetCore.Mvc;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.User.Models;

namespace PickleonProjectSolution.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationController(INotificationService service) => _service = service;

        /// <summary>
        /// GET api/Notification/{userId} — list notifications (latest 50)
        /// </summary>
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetNotifications(int userId)
        {
            if (userId <= 0) return BadRequest(new { success = false, message = "Invalid userId" });

            var list = await _service.GetNotificationsAsync(userId);
            return Ok(new { success = true, data = list });
        }

        /// <summary>
        /// GET api/Notification/count/{userId} — unread count
        /// </summary>
        [HttpGet("count/{userId}")]
        public async Task<IActionResult> GetUnreadCount(int userId)
        {
            if (userId <= 0) return BadRequest(new { success = false, count = 0 });

            var count = await _service.GetUnreadCountAsync(userId);
            return Ok(new { success = true, count });
        }

        /// <summary>
        /// POST api/Notification/markRead  { userId }
        /// </summary>
        [HttpPost("markRead")]
        public async Task<IActionResult> MarkAllRead([FromBody] MarkReadRequest request)
        {
            if (request.UserId <= 0) return BadRequest(new { success = false });

            await _service.MarkAllReadAsync(request.UserId);
            return Ok(new { success = true, message = "All notifications marked as read" });
        }
    }

    // Simple request model for mark-read
    public class MarkReadRequest
    {
        public int UserId { get; set; }
    }
}
