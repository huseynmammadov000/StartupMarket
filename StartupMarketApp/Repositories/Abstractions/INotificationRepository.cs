using StartupMarketApp.Data.Entities;

namespace StartupMarketApp.Repositories.Abstractions;

public interface INotificationRepository:IRepository<Notification>
{
	Task<List<Notification>> GetByReceiverIdAsync(string receiverId);
}
