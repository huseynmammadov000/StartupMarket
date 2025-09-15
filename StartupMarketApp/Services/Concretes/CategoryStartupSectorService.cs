using Mapster;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Models.Requests.CategoryStartupSector;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes;

public class CategoryStartupSectorService(ICategoryStartupSectorRepository categoryStartupSectorRepository):ICategoryStartupSectorService
{
	private readonly ICategoryStartupSectorRepository _categoryStartupSectorRepository = categoryStartupSectorRepository;


	public async Task<GetCategoryStartupSectorResponse?> GetByIdAsync(string id)
	{
		return (await _categoryStartupSectorRepository.GetByIdAsync(id)).Adapt<GetCategoryStartupSectorResponse?>();
	}

	public async Task<List<GetCategoryStartupSectorResponse>> GetAllAsync()
	{
		var result = await _categoryStartupSectorRepository.GetAllAsync();

		return result.Adapt<List<GetCategoryStartupSectorResponse>>();
	}
	public async Task CreateAsync(CreateCategoryStartupSectorRequest request)
	{
		await _categoryStartupSectorRepository.AddAsync(request.Adapt<CategoryStartupSector>());
	}

	public async Task UpdateAsync(UpdateCategoryStartupSectorRequest request)
	{
		await _categoryStartupSectorRepository.UpdateAsync(request.Adapt<CategoryStartupSector>());
	}

	public async Task DeleteAsync(string id)
	{
		await _categoryStartupSectorRepository.DeleteAsync(id);
	}	
}
