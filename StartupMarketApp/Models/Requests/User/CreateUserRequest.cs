using StartupMarketApp.Data.Enums;

namespace StartupMarketApp.Models.Requests.User;

public class CreateUserRequest
{
	public string FullName { get; set; }
	public string UserName { get; set; }
	public string Password { get; set; }
	public string Email { get; set; }
	public string PhoneNumber { get; set; }
	public string Role { get; set; }

	//if Investor

	public string? CompanyName { get; set; }

	public string? CompanyWebsite { get; set; }

	public string? CompanyAddress { get; set; }

}
