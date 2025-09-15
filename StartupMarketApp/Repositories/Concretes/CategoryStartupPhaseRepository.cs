using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes;

public class CategoryStartupPhaseRepository : Repository<CategoryStartupPhase>, ICategoryStartupPhaseRepository
{
	public CategoryStartupPhaseRepository(StartupMarketAppDbContext context) : base(context)
	{
	}
}
