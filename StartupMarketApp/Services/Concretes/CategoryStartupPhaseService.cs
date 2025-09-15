using Mapster;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Models.Requests.CategoryStartupPhase;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes
{
	public class CategoryStartupPhaseService(ICategoryStartupPhaseRepository categoryStartupPhaseRepository) : ICategoryStartupPhaseService
	{
		private readonly ICategoryStartupPhaseRepository _categoryStartupPhaseRepository = categoryStartupPhaseRepository;

		public async Task<GetCategoryStartupPhaseResponse?> GetByIdAsync(string id)
		{
			return (await _categoryStartupPhaseRepository.GetByIdAsync(id)).Adapt<GetCategoryStartupPhaseResponse?>();
		}

		public async Task<List<GetCategoryStartupPhaseResponse>> GetAllAsync()
		{
			var result = await _categoryStartupPhaseRepository.GetAllAsync();

			return result.Adapt<List<GetCategoryStartupPhaseResponse>>();
		}
		public async Task CreateAsync(CreateCategoryStartupPhaseRequest request)
		{
			await _categoryStartupPhaseRepository.AddAsync(request.Adapt<CategoryStartupPhase>());
		}

		public async Task UpdateAsync(UpdateCategoryStartupPhaseRequest request)
		{
			await _categoryStartupPhaseRepository.UpdateAsync(request.Adapt<CategoryStartupPhase>());
		}
		public async Task DeleteAsync(string id)
		{
			await _categoryStartupPhaseRepository.DeleteAsync(id);
		}
	
	}
}
