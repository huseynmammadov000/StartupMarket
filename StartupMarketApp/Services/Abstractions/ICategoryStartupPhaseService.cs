

using StartupMarketApp.Models.Requests.CategoryStartupPhase;
using StartupMarketApp.Models.Responses.Get;

namespace StartupMarketApp.Services.Abstractions;

public interface ICategoryStartupPhaseService
{
	Task<GetCategoryStartupPhaseResponse?> GetByIdAsync(string id);

	Task<List<GetCategoryStartupPhaseResponse>> GetAllAsync();

	Task CreateAsync(CreateCategoryStartupPhaseRequest request);

	Task UpdateAsync(UpdateCategoryStartupPhaseRequest request);

	Task DeleteAsync(string id);
}
