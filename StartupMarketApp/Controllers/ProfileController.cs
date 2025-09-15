using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Requests.Password;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProfileController(IProfileService profileService) : ControllerBase
{
	private readonly IProfileService _profileService  = profileService;


	[HttpGet("get-profile")]
	public async Task<ActionResult<ProfileInfoResponse>> GetProfileAsync()
	{
		return Ok(await _profileService.GetInfo());
	}


	[HttpPost("upload-profile-photo")]
	public async Task<ActionResult> UploadProfilePhoto([FromForm] IFormFile photo)
	{
		await _profileService.UploadProfilePhoto(photo);

		return NoContent();
	}

	[HttpPut("change-password")]
	public async Task<ActionResult<bool>> ChangePassword([FromBody] PasswordChangeRequest request)
	{
		var result = await _profileService.ChangePassword(request);

		return Ok(result);
	}

	[HttpDelete("delete-profile-picture")]
	public async Task<ActionResult> DeleteProfilePicture()
	{
		await _profileService.DeleteProfilePhoto();

		return NoContent();
	}

}
