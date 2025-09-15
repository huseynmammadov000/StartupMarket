using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Models.Requests.Notification;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;
using System.Text.Json;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NotificationController(INotificationService notificationService) : ControllerBase
{
	private readonly INotificationService _notificationService = notificationService;


	

	[HttpPost("send")]
	public async Task<ActionResult<string>> SendNotification(
			[FromBody] SendNotificationRequest request)
	{
		if (string.IsNullOrEmpty(request.SenderId) || string.IsNullOrEmpty(request.ReceiverId))
		{
			return BadRequest("Sender and Receiver IDs are required.");
		}

		// Call the service method to send the notification
	var result = await _notificationService.SendNotification(
			request.SenderId,
			request.SenderName,
			request.ReceiverId,
			request.ReceiverName,
			request.Type,
			request.RelatedEntityId,
			request.RelatedEntityName,
			request.Message
		);

		// Return a response
		return Ok(result);
	}


	[HttpGet("user")]
	public async Task<ActionResult<List<Notification>>> GetUserNotifications()
	{
		var notifications = await _notificationService.GetUserNotifications();
		return Ok(notifications);
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<Notification>> GetNotification(string id)
	{
		return Ok(await _notificationService.GetNotificationAsync(id));
	}

	[HttpGet("notification/{notificationId}")]
	public async Task<ActionResult<GetNotificationResponse>> AcceptResponse(string notificationId)
	{

		return Ok(await _notificationService.AcceptResponseAsync(notificationId));
	}
	// Bildirimi okunmuş olarak işaretler
	[HttpPost("mark-as-read/{notificationId}")]
	public async Task<IActionResult> MarkAsRead(string notificationId)
	{
		await _notificationService.MarkAsRead(notificationId);
		return NoContent();
	}

	// Bildirim isteklerini kabul etme
	[HttpPost("accept/{notificationId}")]
	public async Task<ActionResult<bool>> AcceptRequest(string notificationId)
	{
		return Ok(await _notificationService.AcceptRequest(notificationId));
	}

	// Bildirim isteklerini reddetme
	[HttpPost("reject/{notificationId}")]
	public async Task<IActionResult> RejectRequest(string notificationId)
	{
		await _notificationService.RejectRequest(notificationId);
		return NoContent();
	}
}
