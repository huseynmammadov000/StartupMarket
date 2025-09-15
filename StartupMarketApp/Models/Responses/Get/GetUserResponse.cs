using StartupMarketApp.Data.Enums;

namespace StartupMarketApp.Models.Responses.Get;

public class GetUserResponse
{
	public string Id { get; set; }

	public string FullName { get; set; }

	public string UserName { get; set; }

	public string Email { get; set; }

	public string PhoneNumber { get; set; }

	public Role Role { get; set; }
	public string? ProfileUrl { get; set; }
}
