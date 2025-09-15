using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes;

public class StartupRepository : Repository<Startup>, IStartupRepository
{
	private readonly StartupMarketAppDbContext _context;
	public StartupRepository(StartupMarketAppDbContext context) : base(context)
	{
		_context = context;
	}

	public async Task<Startup> GetByIdWithEntrepreneursAsync(string startupId)
	{
		return await _context.Startups
							 .Include(s => s.Entrepreneur)
							 .FirstOrDefaultAsync(s => s.Id == startupId);
	}
	 
	public async Task<Startup> GetByIdAsync(string id)
	{
		return await _context.Startups
	  .Include(s => s.CategoryStartupPhase) 
	  .Include(s => s.CategoryStartupSector) 
	  .Include(s => s.CategoryStartupEmployeeCount) 
	  .Include(s => s.Entrepreneur) 
	  .Include(s=> s.SocialMedia)
	  .FirstOrDefaultAsync(s => s.Id == id);
	}
}

