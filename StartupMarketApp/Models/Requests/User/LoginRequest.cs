namespace StartupMarketApp.Models.Requests.User;

public class LoginRequest
{
	public string? UsernameOrEmail { get; set; }

	public string Password { get; set; } = null!;
}
