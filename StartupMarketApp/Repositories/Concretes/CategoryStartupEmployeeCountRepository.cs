using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes;

public class CategoryStartupEmployeeCountRepository : Repository<CategoryStartupEmployeeCount>, ICategoryStartupEmployeeCountRepository
{
	public CategoryStartupEmployeeCountRepository(StartupMarketAppDbContext context) : base(context)
	{
	}
}
