using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RadarController(IRadarService radarService) : ControllerBase
{
	private readonly IRadarService _radarService = radarService;


	[HttpGet("get-by-id-with-startups")]
	public async Task<ActionResult<GetRadarResponse>> GetByIdWithStartupsAsync(string radarId)
	{
		return Ok(await _radarService.GetByIdWithStartupsAsync(radarId));
	}

	[HttpPost("add-startup-to-radar")]
	public async Task<ActionResult> AddStartupToRadarAsync(string startupId)
	{
		await _radarService.AddStartupToRadarAsync( startupId);

		return NoContent();
	}


	[HttpDelete("remove-startup-to-radar")]
	public async Task<ActionResult> RemoveStartupToRadarAsync(string startupId)
	{
		await _radarService.RemoveStartupToRadarAsync(startupId);

		return NoContent();
	}

	[HttpGet("check-radar")]
	public async Task<ActionResult<bool>> CheckRadarAsync(string startupId)
	{
		var result = await _radarService.CheckRadarAsync(startupId);

		return Ok(result);
	}
}
