using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes;

public class PortfolioRepository : Repository<Portfolio>, IPortfolioRepository
{
	private readonly StartupMarketAppDbContext _context;
	public PortfolioRepository(StartupMarketAppDbContext context) : base(context)
	{
		_context = context;
	}

	public async Task<Portfolio> GetByInvestorIdAsync(string investorId)
	{
		return await _context.Portfolios
							 .Include(p => p.Startups)
							 .FirstOrDefaultAsync(p => p.InvestorId == investorId);
	}
}
