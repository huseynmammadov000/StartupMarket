using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Data.Enums;
using StartupMarketApp.Models.Requests.Token;
using StartupMarketApp.Models.Requests.User;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Services.Abstractions;
using StartupMarketApp.Services.Concretes;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
	private readonly IAuthService _authService = authService;


	[HttpPost("register")]
	public async Task<ActionResult<BaseModelCreationResponse>> Register([FromBody] CreateUserRequest request)
	{
		try
		{
			var result = await _authService.RegisterAsync(request);

			return Ok(result);
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPost("login")]
	public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest request)
	{
		try
		{
			return Ok(await _authService.LoginAsync(request));
		}
		catch (Exception ex)
		{

			return BadRequest(ex.Message);
		}
	}

	[HttpPost("refresh")]
	public async Task<IActionResult> Refresh([FromRoute] string role, [FromBody] RefreshTokenRequest request)
	{
		try
		{
			var response = await _authService.RefreshTokenAsync(request, role);

			if (response == null)
			{
				return Unauthorized("Invalid or expired refresh token.");
			}

			return Ok(response);
		}
		catch (Exception ex)
		{

			return BadRequest(ex.Message);
		}
	}
}
