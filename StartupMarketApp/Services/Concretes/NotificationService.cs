using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Data.Enums;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Providers;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes;

public class NotificationService(INotificationRepository notificationRepository, StartupMarketAppDbContext dbContext, IUserProvider userProvider,IPortfolioRepository portfolioRepository,IUserRepository userRepository,IStartupRepository startupRepository) : INotificationService
{
	private readonly INotificationRepository _notificationRepository = notificationRepository;
	private readonly StartupMarketAppDbContext _dbContext = dbContext;
	private readonly IUserProvider _userProvider = userProvider;
	private readonly IPortfolioRepository _portfolioRepository = portfolioRepository;
	private readonly IUserRepository _userRepository = userRepository;
	private readonly IStartupRepository _startupRepository = startupRepository;




	public async Task<Notification> SendNotification(string senderId,string senderName, string receiverId,string receiverName, NotificationType type, string? relatedEntityId = null,string? relatedEntityName = null, string? message = null)
	{
		var notification = new Notification
		{
			Id = Guid.NewGuid().ToString(),
			SenderId = senderId,
			SenderName = senderName,
			ReceiverId = receiverId,
			ReceiverName = receiverName,
			Type = type,
			RelatedEntityId = relatedEntityId,
			RelatedEntityName = relatedEntityName,
			CreatedAt = DateTime.UtcNow,
			IsAccepted = false,
			IsRead = false,
			Message = message
		};

		if(notification.Type == NotificationType.ChatRequest || notification.Type == NotificationType.PortfolioRequest)
			notification.Pending = true;

		_dbContext.Notifications.Add(notification);
		await _dbContext.SaveChangesAsync();

		return notification;


	}

	public async Task<List<Notification>> GetUserNotifications()
	{
		var userId = _userProvider.GetId();

		if (userId == null)
		{
			throw new ArgumentNullException(nameof(userId));
		}

		return await _dbContext.Notifications
		.Where(n => n.ReceiverId == userId )
		.OrderByDescending(n => n.CreatedAt)
		.ToListAsync();

	}

	public async Task MarkAsRead(string notificationId)
	{
		var notification = await _dbContext.Notifications.FindAsync(notificationId);
		if (notification != null)
		{
			notification.IsRead = true;
			_dbContext.Notifications.Update(notification);

			await _dbContext.SaveChangesAsync();
		}
	}

	public async Task<bool> AcceptRequest(string notificationId)
	{
		bool response = false;
		var notification = await _dbContext.Notifications.FindAsync(notificationId);
		if(notification.Type == NotificationType.PortfolioRequest)
		{
			if (notification != null)
			{


				var investor =(Investor) await _userRepository.GetByIdAsync(notification.SenderId);
				if (investor == null)
					throw new Exception("Investor not found");

				var portfolio = await _portfolioRepository.GetByIdAsync(investor.PortfolioId);

				if(portfolio == null)
				{
					throw new Exception("Portfolio not found");
				}

				var startup = await _startupRepository.GetByIdAsync(notification.RelatedEntityId);

				if (startup == null) throw new Exception("Startup not found");

				if (startup.PortfolioId == null)
				{

					if (portfolio.Startups == null)
					{
						portfolio.Startups = new List<Startup>();
					}

					portfolio.Startups.Add(startup);

					await _portfolioRepository.UpdateAsync(portfolio);

					response = true;

					await SendNotification(notification.ReceiverId, notification.ReceiverName, notification.SenderId, notification.SenderName, NotificationType.PortfolioAccepted, notification.RelatedEntityId, notification.RelatedEntityName, "Portfoliyoa startup elave etmek isteyi qebul edildi");

					
					notification.Type = NotificationType.PortfolioAccepted;

					
				}
				notification.IsAccepted = true;
				notification.Pending = false;
				if (!response)
					notification.Type = NotificationType.PortfolioRejected;

				_dbContext.Notifications.Update(notification);
				await _dbContext.SaveChangesAsync();

				await SendNotification(notification.ReceiverId, notification.ReceiverName, notification.SenderId, notification.SenderName, NotificationType.PortfolioRejected, notification.RelatedEntityId, notification.RelatedEntityName, "Bu Startupin artiq basqa investoru var");
			}
		}
		else if(notification.Type == NotificationType.ChatAccepted)
		{
			if(notification != null)
			{
				notification.IsAccepted = true;
				notification.Pending = false;
				await _dbContext.SaveChangesAsync();
				await SendNotification(notification.ReceiverId, notification.ReceiverName, notification.SenderId, notification.SenderName, NotificationType.ChatAccepted, notification.RelatedEntityId, notification.RelatedEntityName, notification.Message);

				response = true;

			}
		}

		return response;
		
	}

	public async Task RejectRequest(string notificationId)
	{
		var notification = await _dbContext.Notifications.FindAsync(notificationId);
		if (notification != null && notification.Type == NotificationType.PortfolioRequest)
		{
			notification.IsAccepted = false;
			notification.Pending = false;
			notification.Type = NotificationType.PortfolioRejected;

			_dbContext.Notifications.Update(notification);
			await _dbContext.SaveChangesAsync();

			// Reddedildiğini karşı tarafa bildirmek için yeni bir bildirim gönder
			await SendNotification(notification.ReceiverId, notification.ReceiverName, notification.SenderId, notification.SenderName, NotificationType.PortfolioRejected, notification.RelatedEntityId, notification.RelatedEntityName, "Portfoliyoa startup elave etmek isteyi redd edildi");
		}
	}

	public async Task<Notification> GetNotificationAsync(string id)
	{
		var notification = await _notificationRepository.GetByIdAsync(id);

		if (notification == null)
		{
			throw new ArgumentNullException(nameof(notification));
		}

		return notification;
	}

	public async Task<GetNotificationResponse> AcceptResponseAsync(string notificationId)
	{
		var notification = await _notificationRepository.GetByIdAsync(notificationId);

		if (notification == null)
		{
			throw new ArgumentNullException(nameof(notification));
		}

		var response = new GetNotificationResponse()
		{
			IsAccepted = notification.IsAccepted,
			Pending = notification.Pending,
		};

		return response;
	}
}
