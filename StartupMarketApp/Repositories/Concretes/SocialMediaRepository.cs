using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes
{
	public class SocialMediaRepository : Repository<SocialMedia>, ISocialMediaRepository
	{
		public SocialMediaRepository(StartupMarketAppDbContext context) : base(context)
		{
		}
	}
}
