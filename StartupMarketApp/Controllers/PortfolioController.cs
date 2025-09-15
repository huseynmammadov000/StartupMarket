using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;
using StartupMarketApp.Services.Concretes;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PortfolioController(IPortfolioService portfolioService) : ControllerBase
{
	private readonly IPortfolioService _portfolioService = portfolioService;

	[HttpGet("get-portfolio-by-id")]
	public async Task<ActionResult<GetPortfolioResponse>> GetByIdAsync(string id)
	{
		return Ok(await _portfolioService.GetByIdAsync(id));
	}

	[HttpPost("request-add-startup")]
	public async Task<ActionResult> RequestToAddStartupAsync([FromQuery] string investorId, [FromQuery] string startupId)
	{
		await _portfolioService.RequestToAddStartupAsync(investorId, startupId);

		return NoContent();
	}


	[HttpPost("confirm-add-startup")]
	public async Task<IActionResult> ConfirmAddStartupAsync([FromQuery] string notificationId, [FromQuery] bool isAccepted)
	{
		bool result = await _portfolioService.ConfirmAddStartupAsync(notificationId, isAccepted);

		if (!result)
			return BadRequest(new { message = "Startup could not be added or notification was not found." });

		return Ok(new { message = isAccepted ? "Startup has been added to the portfolio." : "Addition was declined." });
	}

	[HttpGet("check-portfolio")]
	public async Task<ActionResult<bool>> CheckPortfolioAsync(string startupId)
	{
		var result = await _portfolioService.CheckPortfolioAsync(startupId);

		return Ok(result);
	}

	[HttpGet("check-startup-investor")]
	public async Task<ActionResult<string>> CheckStartupInvestorAsync(string startupId)
	{
		var result = await _portfolioService.CheckStartupInvestor(startupId);

		return Ok(result);
	}
}
