using StartupMarketApp.Data.Enums;

namespace StartupMarketApp.Models.Responses.Get;

public class ProfileInfoResponse
{
	public string Id { get; set; }
	public string FullName { get; set; }
	public string UserName { get; set; }
	public string Email { get; set; }
	public string? PhoneNumber { get; set; }
	public string ProfileUrl { get; set; } = string.Empty;

	public string? CompanyId { get; set; }
	public string? CompanyName { get; set; } 
	public string? CompanyAddress { get; set; }
	public string? CompanyWebsite { get; set; }
	public string Role { get; set; }
}
