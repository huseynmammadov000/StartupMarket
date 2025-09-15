using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StartupMarketApp.Models.Requests.User;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Pagination;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService) : ControllerBase
{
	private readonly IUserService _userService = userService;

	[HttpGet("get-by-id")]
	public async Task<ActionResult<GetUserResponse>> GetByIdAsync(string id)
	{
		try
		{
			return Ok(await _userService.GetUserByIdAsync(id));
		}
		catch (Exception ex)
		{

			return BadRequest(ex.Message);
		}
	}


	[HttpGet("check-user")]
	public async Task<ActionResult<bool>> CheckUser(string id)
	{
		return Ok(await _userService.CheckUserAsync(id));
	}


	[HttpGet("get-by-email")]
	public async Task<ActionResult<GetUserResponse>> GetByEmailAsync(string email)
	{
		try
		{
			return Ok(await _userService.GetUserByEmailAsync(email));
		}
		catch (Exception ex)
		{

			return BadRequest(ex.Message);
		}
	}

	[HttpGet("get-all")]
	public async Task<ActionResult<List<GetUserResponse>>> GetAllAsync()
	{
		try
		{
			var users = await _userService.GetAllUsersAsync();
			return Ok(users.ToList());
		}
		catch (Exception ex)
		{

			return BadRequest(ex.Message);
		}
	}

	[HttpGet("get-all-investors")]
	public async Task<ActionResult<PaginatedListDto<GetUserResponse>>> GetAllInvestorsAsync([FromQuery] PaginationRequest request)
	{
		var result = await _userService.GetAllInvestorsAsync(request);

		return Ok(result);
	}


	[HttpPut("update")]
	public async Task<ActionResult> UpdateAsync([FromBody] UpdateUserRequest request)
	{
		try
		{
			await _userService.UpdateUserAsync(request);

			return Ok();
		}
		catch (Exception ex)
		{

			return BadRequest(ex.Message);
		}
	}


	[HttpDelete("delete")]
	public async Task<ActionResult> DeleteAsync(string Id)
	{
		try
		{
			await _userService.DeleteUserAsync(Id);
			return Ok();
		}
		catch (Exception ex)
		{

			return BadRequest(ex.Message);
		}
	}
}
