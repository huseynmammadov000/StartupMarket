

using StartupMarketApp.Models.Requests.CategoryStartupSector;
using StartupMarketApp.Models.Responses.Get;

namespace StartupMarketApp.Services.Abstractions;

public interface ICategoryStartupSectorService
{
	Task<GetCategoryStartupSectorResponse?> GetByIdAsync(string id);

	Task<List<GetCategoryStartupSectorResponse>> GetAllAsync();

	Task CreateAsync(CreateCategoryStartupSectorRequest request);

	Task UpdateAsync(UpdateCategoryStartupSectorRequest request);

	Task DeleteAsync(string id);
}
