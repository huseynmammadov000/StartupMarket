using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Requests.Company;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompanyController(ICompanyService companyService) : ControllerBase
{
	private readonly ICompanyService _companyService = companyService;


	[HttpGet("get-company-by-id")]
	public async Task<ActionResult<GetCompanyResponse>> GetByIdAsync(string companyId)
	{
		return Ok(await _companyService.GetByIdAsync(companyId));
	}

	[HttpPost("create-company")]
	public async Task<ActionResult> CreateAsync([FromBody] CreateCompanyRequest request)
	{
		await _companyService.CreateAsync(request);

		return NoContent();
	}

	[HttpPut("update-company")] 
	public async Task<ActionResult> UpdateAsync([FromBody] UpdateCompanyRequest request)
	{
		await _companyService.UpdateAsync(request);

		return NoContent();
	}

	[HttpDelete("delete-company")] 
	public async Task<ActionResult> DeleteAsync(string id)
	{
		await _companyService.DeleteAsync(id);

		return NoContent();
	}

}
