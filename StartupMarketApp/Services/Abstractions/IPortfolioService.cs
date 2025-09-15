using StartupMarketApp.Data.Entities;
using StartupMarketApp.Data.Enums;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Services.Abstractions;

public interface IPortfolioService
{
	Task RequestToAddStartupAsync(string investorId, string startupId);
	Task<bool> ConfirmAddStartupAsync(string notificationId, bool isAccepted);

	Task<GetPortfolioResponse?> GetByIdAsync(string id);
	Task<bool> CheckPortfolioAsync(string startupId);

	Task<string> CheckStartupInvestor (string startupId);
}
