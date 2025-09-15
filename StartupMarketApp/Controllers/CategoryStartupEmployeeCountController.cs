using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Requests.CategoryStartupEmployeeCount;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryStartupEmployeeCountController(ICategoryStartupEmployeeCountService categoryStartupEmployeeCountService) : ControllerBase
{
	private readonly ICategoryStartupEmployeeCountService _categoryStartupEmployeeCountService = categoryStartupEmployeeCountService;

	[HttpGet("get-category-startup-employee-count-by-id")]
	public async Task<ActionResult<GetCategoryStartupEmployeeCountResponse>> GetByIdAsync(string id)
	{
		return Ok(await _categoryStartupEmployeeCountService.GetByIdAsync(id));
	}

	[HttpGet("get-all-category-startup-employee-count")]
	public async Task<ActionResult<List<GetCategoryStartupEmployeeCountResponse>>> GetAllAsync()
	{
		return Ok(await _categoryStartupEmployeeCountService.GetAllAsync());
	}

	[HttpPost("create-category-startup-employee-count")]
	public async Task<ActionResult> CreateAsync([FromBody] CreateCategoryStartupEmployeeCountRequest request)
	{
		await _categoryStartupEmployeeCountService.CreateAsync(request);

		return NoContent();
	}

	[HttpPut("update-category-startup-employee-count")]
	public async Task<ActionResult> UpdateAsync([FromBody] UpdateCategoryStartupEmployeeCountRequest request)
	{
		await _categoryStartupEmployeeCountService.UpdateAsync(request);

		return NoContent();
	}


	[HttpDelete("delete-category-startup-employee-count")]
	public async Task<ActionResult> DeleteAsync(string id)
	{
		await _categoryStartupEmployeeCountService.DeleteAsync(id);

		return NoContent();
	}


}
