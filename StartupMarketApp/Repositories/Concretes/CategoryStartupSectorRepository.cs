using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes;

public class CategoryStartupSectorRepository : Repository<CategoryStartupSector>, ICategoryStartupSectorRepository
{
	public CategoryStartupSectorRepository(StartupMarketAppDbContext context) : base(context)
	{
	}
}
