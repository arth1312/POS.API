using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using POS.Services.Interfaces;
using POS.ViewModel;

namespace POS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationApiController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationApiController(INotificationService service)
        {
            _service = service;
        }

        [HttpPost("InsertNotification")]
        public async Task<IActionResult> InsertNotification([FromBody] NotificationInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertNotificationAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetNotifications/{userId}")]
        public async Task<IActionResult> GetNotifications(long userId)
        {
            var result = await _service.GetNotificationsAsync(userId);
            return Ok(result);
        }

        [HttpPut("MarkAllAsRead/{userId}")]
        public async Task<IActionResult> MarkAllAsRead(long userId)
        {
            var result = await _service.MarkAllAsReadAsync(userId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("DeleteNotification/{notificationId}")]
        public async Task<IActionResult> DeleteNotification(long notificationId)
        {
            var result = await _service.DeleteNotificationAsync(notificationId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetUnreadCount/{userId}")]
        public async Task<IActionResult> GetUnreadCount(long userId)
        {
            var result = await _service.GetUnreadCountAsync(userId);
            return Ok(result);
        }

        [HttpPost("SoftDeleteOldNotifications")]
        public async Task<IActionResult> SoftDeleteOldNotifications([FromBody] SoftDeleteOldNotificationsRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.SoftDeleteOldNotificationsAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("DebugNotifications")]
        public async Task<IActionResult> DebugNotifications()
        {
            var ds = await _service.GetNotificationsAsync(2);
            return Ok(ds);
        }
    }
}
