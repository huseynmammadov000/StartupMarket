using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Requests.File;
using StartupMarketApp.Models.Requests.Startup;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Pagination;
using StartupMarketApp.Services.Abstractions;
using StartupMarketApp.Services.Concretes;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StartupController(IStartupService startupService) : ControllerBase
{
	private readonly IStartupService _startupService = startupService;


	[HttpGet("{id}")]
	public async Task<ActionResult<GetStartupResponse>> GetByIdAsync(string id)
	{
		var result = await _startupService.GetByIdAsync(id);
		if (result == null) return NotFound();
		return Ok(result);
	}

	[HttpGet("{startupId}/entrepreneurs")]
	public async Task<ActionResult<GetStartupResponse>> GetByIdWithEntrepreneursAsync(string startupId)
	{
		var result = await _startupService.GetByIdWithEntrepreneursAsync(startupId);
		if (result == null) return NotFound();
		return Ok(result);
	}

	[HttpGet]
	public async Task<ActionResult<List<GetStartupResponse>>> GetAllAsync()
	{
		var result = await _startupService.GetAllAsync();
		return Ok(result);
	}

	[HttpGet("get-home-startups")]
	public async Task<ActionResult<List<GetStartupResponse>>> GetHomeStartupsAsync()
	{
		var result = await _startupService.GetHomeStartups();
		return Ok(result);
	}
	[HttpGet("get-all-startup")]
	public async Task<ActionResult<PaginatedListDto<GetStartupResponse>>> GetAllWithPagination([FromQuery] PaginationRequest paginationRequest, [FromQuery] string? phases, [FromQuery] string? sectors, [FromQuery] string? employeeCounts, string search)
	{
		var phaseList = !string.IsNullOrEmpty(phases) ? phases.Split(',').ToList() : new List<string>();
		var sectorList = !string.IsNullOrEmpty(sectors) ? sectors.Split(',').ToList() : new List<string>();
		var employeeCountList = !string.IsNullOrEmpty(employeeCounts) ? employeeCounts.Split(',').ToList() : new List<string>();

		

		var paginatedStartups = await _startupService.GetAllWithPaginationAsync(paginationRequest, phaseList, sectorList, employeeCountList,search);

		return Ok(paginatedStartups);
	}

	[HttpGet("get-portfolio-startups")]
	public async Task<ActionResult<PaginatedListDto<GetStartupResponse>>> GetPortfolioStartupsAsync([FromQuery] PaginationRequest paginationRequest, [FromQuery] string? phases, [FromQuery] string? sectors, [FromQuery] string? employeeCounts, string search, string userId)
	{ 
		var phaseList = !string.IsNullOrEmpty(phases) ? phases.Split(',').ToList() : new List<string>();
		var sectorList = !string.IsNullOrEmpty(sectors) ? sectors.Split(',').ToList() : new List<string>();
		var employeeCountList = !string.IsNullOrEmpty(employeeCounts) ? employeeCounts.Split(',').ToList() : new List<string>();

		var result = await _startupService.GetPortfolioStartupsAsync(paginationRequest,phaseList,sectorList,employeeCountList,search,userId);
		return Ok(result);
	}

	[HttpGet("get-user-startups")]
	public async Task<ActionResult<PaginatedListDto<GetStartupResponse>>> GetUserStartupsAsync([FromQuery] PaginationRequest paginationRequest, string userId, [FromQuery] string search, [FromQuery] string status)
	{
		var result = await _startupService.GetUserStartupsAsync(paginationRequest, userId,search,status);
		return Ok(result);
	}

	[HttpGet("get-radar-startups")]
	public async Task<ActionResult<PaginatedListDto<GetStartupResponse>>> GetRadarStartupssAsync([FromQuery] PaginationRequest paginationRequest, [FromQuery] string? phases, [FromQuery] string? sectors, [FromQuery] string? employeeCounts, string search)
	{
		var phaseList = !string.IsNullOrEmpty(phases) ? phases.Split(',').ToList() : new List<string>();
		var sectorList = !string.IsNullOrEmpty(sectors) ? sectors.Split(',').ToList() : new List<string>();
		var employeeCountList = !string.IsNullOrEmpty(employeeCounts) ? employeeCounts.Split(',').ToList() : new List<string>();

		var result = await _startupService.GetRadarStartupsAsync(paginationRequest,phaseList,sectorList,employeeCountList,search);
		return Ok(result);
	}


	[HttpPost]
	public async Task<ActionResult<BaseModelCreationResponse>> CreateAsync([FromBody] CreateStartupRequest request)
	{
		var result  = await _startupService.CreateAsync(request);
		return Ok(result);
	}

	[HttpPost("upload-startup-photo")]
	public async Task<ActionResult> UploadProfilePhoto([FromForm] IFormFile photo,string startupId)
	{
		await _startupService.UploadStartupCoverPhoto(photo,startupId);

		return NoContent();
	}

	[HttpPost("upload-files")]
	public async Task<ActionResult> UploadFiles([FromForm] UploadFilesRequest request,string startupId)
	{
		await _startupService.UploadFilesAsync(request,startupId);

		return NoContent();
	}


	[HttpPut]
	public async Task<IActionResult> UpdateAsync([FromBody] UpdateStartupRequest request)
	{
		await _startupService.UpdateAsync(request);
		return NoContent();
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteAsync(string id)
	{
		await _startupService.DeleteAsync(id);
		return NoContent();
	}
}
