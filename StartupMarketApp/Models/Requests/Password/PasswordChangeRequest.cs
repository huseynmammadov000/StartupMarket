namespace StartupMarketApp.Models.Requests.Password;

public class PasswordChangeRequest
{
	public string CurrentPassword { get; set; } = null!;

	public string NewPassword { get; set; } = null!;

	public string PasswordConfirm { get; set; } = null!;
}
