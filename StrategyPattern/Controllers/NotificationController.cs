using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StrategyPattern.Interfaces;
using StrategyPattern.Models;

namespace StrategyPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendNotification([FromBody] NotificationMessage message)
        {
            var result = await _notificationService.SendNotificationAsync(message);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
