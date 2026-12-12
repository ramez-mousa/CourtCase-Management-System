using CourtCase.API.DTOs;
using CourtCase.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourtCase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly CommitteeService _committeeService;

    public NotificationsController(CommitteeService committeeService)
    {
        _committeeService = committeeService;
    }

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<NotificationDto>>> GetUserNotifications(int userId)
    {
        var notifications = await _committeeService.GetUserNotificationsAsync(userId);
        return Ok(notifications);
    }

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var updated = await _committeeService.MarkNotificationAsReadAsync(id);
        if (!updated)
        {
            return NotFound(new { message = "الإشعار غير موجود." });
        }

        return Ok(new { message = "تم تعليم الإشعار كمقروء." });
    }
}