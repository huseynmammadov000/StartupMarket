using StartupMarketApp.Data.Enums;

namespace StartupMarketApp.Data.Entities;

public class User:BaseEntity
{
	public string FullName { get; set; }
	public string UserName { get; set; }
	public string Password { get; set; }
	public string? ProfileUrl { get; set; } = null!;

	public string Email { get; set; }

	public string? PhoneNumber { get; set; }
	public string? RefreshToken { get; set; }
	public DateTime? RefreshTokenExpiry { get; set; }

	public Role Role { get; set; }	
}
