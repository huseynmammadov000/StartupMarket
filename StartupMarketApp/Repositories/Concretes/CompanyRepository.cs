using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes;

public class CompanyRepository : Repository<Company>, ICompanyRepository
{
	public CompanyRepository(StartupMarketAppDbContext context) : base(context)
	{
	}
}
