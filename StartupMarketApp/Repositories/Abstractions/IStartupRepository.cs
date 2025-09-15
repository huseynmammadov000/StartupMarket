using StartupMarketApp.Data.Entities;

namespace StartupMarketApp.Repositories.Abstractions;

public interface IStartupRepository : IRepository<Startup>
{
	Task<Startup> GetByIdWithEntrepreneursAsync(string startupId);
}
