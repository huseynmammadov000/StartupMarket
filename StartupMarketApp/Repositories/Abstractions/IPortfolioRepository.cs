using StartupMarketApp.Data.Entities;

namespace StartupMarketApp.Repositories.Abstractions;

public interface IPortfolioRepository:IRepository<Portfolio>
{
	Task<Portfolio> GetByInvestorIdAsync(string investorId);
}
