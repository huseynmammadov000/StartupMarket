using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Requests.CategoryStartupPhase;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryStartupPhaseController(ICategoryStartupPhaseService categoryStartupPhaseService) : ControllerBase
{
	private readonly ICategoryStartupPhaseService _categoryStartupPhaseService = categoryStartupPhaseService;


	[HttpGet("get-category-startup-phase-by-id")]
	public async Task<ActionResult<GetCategoryStartupPhaseResponse>> GetByIdAsync(string id)
	{
		return Ok(await _categoryStartupPhaseService.GetByIdAsync(id));	
	}

	[HttpGet("get-all-category-startup-phase")]
	public async Task<ActionResult<List<GetCategoryStartupPhaseResponse>>> GetAllAsync()
	{
		return Ok(await _categoryStartupPhaseService.GetAllAsync());
	}

	[HttpPost("create-category-startup-phase")]
	public async Task<ActionResult> CreateAsync([FromBody] CreateCategoryStartupPhaseRequest request)
	{
		await _categoryStartupPhaseService.CreateAsync(request);

		return NoContent();
	}

	[HttpPut("update-category-startup-phase")]
	public async Task<ActionResult> UpdateAsync([FromBody] UpdateCategoryStartupPhaseRequest request)
	{
		await _categoryStartupPhaseService.UpdateAsync(request);

		return NoContent();
	}

	[HttpDelete("delete-category-startup-phase")]
	public async Task<ActionResult> DeleteAsync(string id)
	{
		await _categoryStartupPhaseService.DeleteAsync(id);

		return NoContent();
	}
}
