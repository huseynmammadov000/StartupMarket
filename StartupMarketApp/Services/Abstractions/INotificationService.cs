using StartupMarketApp.Data.Entities;
using StartupMarketApp.Data.Enums;
using StartupMarketApp.Models.Responses.Get;

namespace StartupMarketApp.Services.Abstractions;

public interface INotificationService
{
	
	Task<Notification> SendNotification(string senderId,string senderName, string receiverId, string receiverName, NotificationType type, string? relatedEntityId = null, string? relatedEntityName = null, string? message = null);

	
	Task<List<Notification>> GetUserNotifications();


	Task<Notification> GetNotificationAsync(string id);

	
	Task MarkAsRead(string notificationId);

	
	Task<bool> AcceptRequest(string notificationId);

	Task RejectRequest(string notificationId);

	Task<GetNotificationResponse> AcceptResponseAsync(string notificationId);
}
