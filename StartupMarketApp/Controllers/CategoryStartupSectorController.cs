using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Requests.CategoryStartupSector;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryStartupSectorController(ICategoryStartupSectorService categoryStartupSectorService) : ControllerBase
{
	private readonly ICategoryStartupSectorService _categoryStartupSectorService = categoryStartupSectorService;


	[HttpGet("get-category-startup-sector-by-id")]
	public async Task<ActionResult<GetCategoryStartupSectorResponse>> GetByIdAsycn(string id)
	{
		return Ok(await _categoryStartupSectorService.GetByIdAsync(id));
	}

	[HttpGet("get-all-category-startup-sector")]
	public async Task<ActionResult<List<GetCategoryStartupSectorResponse>>> GetAllAsync()
	{
		return Ok(await _categoryStartupSectorService.GetAllAsync());
	}

	[HttpPost("create-category-startup-sector")]
	public async Task<ActionResult> CreateAsync([FromBody] CreateCategoryStartupSectorRequest request)
	{
		await _categoryStartupSectorService.CreateAsync(request);

		return NoContent();
	}

	[HttpPut("update-category-startup-sector")]
	public async Task<ActionResult> UpdateAsync([FromBody] UpdateCategoryStartupSectorRequest request)
	{
		await _categoryStartupSectorService.UpdateAsync(request);

		return NoContent();
	}

	[HttpDelete("delete-category-startup-sector")]
	public async Task<ActionResult> DeleteAsync(string id)
	{
		await _categoryStartupSectorService.DeleteAsync(id);

		return NoContent();
	}
}
