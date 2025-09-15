

using StartupMarketApp.Models.Requests.CategoryStartupEmployeeCount;
using StartupMarketApp.Models.Responses.Get;

namespace StartupMarketApp.Services.Abstractions;

public interface ICategoryStartupEmployeeCountService
{
	Task<GetCategoryStartupEmployeeCountResponse?> GetByIdAsync(string id);

	Task<List<GetCategoryStartupEmployeeCountResponse>> GetAllAsync();

	Task CreateAsync(CreateCategoryStartupEmployeeCountRequest request);

	Task UpdateAsync(UpdateCategoryStartupEmployeeCountRequest request);

	Task DeleteAsync(string id);
}
