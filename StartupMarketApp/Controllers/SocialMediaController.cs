using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Requests.SocialMedia;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SocialMediaController(ISocialMediaService socialMediaService): ControllerBase
{
	private readonly ISocialMediaService _socialMediaService = socialMediaService;

	[HttpGet("get-social-medias-by-id")]
	public async Task<ActionResult<GetSocialMediaResponse>> GetByIdAsync(string id)
	{
		return Ok(await _socialMediaService.GetByIdAsync(id));
	}

	[HttpPost("create-social-medias")]
	public async Task<ActionResult> CreateAsync([FromBody] CreateSocialMediaRequest request)
	{
		await _socialMediaService.CreateAsync(request);

		return NoContent();
	}

	[HttpPut("update-social-medias")]
	public async Task<ActionResult> UpdateAsync([FromBody] UpdateSocialMediaRequest request)
	{
		await _socialMediaService.UpdateAsync(request);

		return NoContent();
	}
}
