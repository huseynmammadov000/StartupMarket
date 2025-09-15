using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes;

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
	private StartupMarketAppDbContext _context;
	public NotificationRepository(StartupMarketAppDbContext context) : base(context)
	{
		_context = context;
	}

	public async Task<List<Notification>> GetByReceiverIdAsync(string receiverId)
	{
		return await _context.Notifications
			.Where(n => n.ReceiverId == receiverId)
			.OrderByDescending(n => n.CreatedAt)
			.ToListAsync();
	}
}
