using StartupMarketApp.Data.Enums;

namespace StartupMarketApp.Models.Requests.Notification;

public class SendNotificationRequest
{
	public string SenderId { get; set; }
	public string SenderName { get; set; }
	public string ReceiverId { get; set; }
	public string ReceiverName { get; set; }
	public NotificationType Type { get; set; }
	public string? RelatedEntityId { get; set; }
	public string? RelatedEntityName { get; set; }
	public string? Message { get; set; }
}
