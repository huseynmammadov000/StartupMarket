using Mapster;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Models.Requests.CategoryStartupEmployeeCount;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes;

public class CategoryStartupEmployeeCountService(ICategoryStartupEmployeeCountRepository categoryStartupEmployeeCountRepository) : ICategoryStartupEmployeeCountService
{
	private readonly ICategoryStartupEmployeeCountRepository _categoryStartupEmployeeCountRepository = categoryStartupEmployeeCountRepository;

	public async Task<GetCategoryStartupEmployeeCountResponse?> GetByIdAsync(string id)
	{
		return (await _categoryStartupEmployeeCountRepository.GetByIdAsync(id)).Adapt<GetCategoryStartupEmployeeCountResponse>();
	}

	public async Task<List<GetCategoryStartupEmployeeCountResponse>> GetAllAsync()
	{
		var result = await _categoryStartupEmployeeCountRepository.GetAllAsync();

		return result.Adapt<List<GetCategoryStartupEmployeeCountResponse>>();
	}
	public async Task CreateAsync(CreateCategoryStartupEmployeeCountRequest request)
	{
		await _categoryStartupEmployeeCountRepository.AddAsync(request.Adapt<CategoryStartupEmployeeCount>());
	}

	public async Task UpdateAsync(UpdateCategoryStartupEmployeeCountRequest request)
	{
		await _categoryStartupEmployeeCountRepository.UpdateAsync(request.Adapt<CategoryStartupEmployeeCount>());
	}

	public async Task DeleteAsync(string id)
	{
		await _categoryStartupEmployeeCountRepository.DeleteAsync(id);
	}
	
}
