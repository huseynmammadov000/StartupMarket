namespace StartupMarketApp.Models.Responses.Create;

public class CreateUserResponse
{
	public string Id { get; set; }
	public string AccessToken { get; set; } = null!;
	public string RefreshToken { get; set; } = null!;
}
