namespace StartupMarketApp.Data.Entities;

public class SocialMedia : BaseEntity
{
	public string? Facebook { get; set; }
	public string? Twitter { get; set; }
	public string? Instagram { get; set; }
	public string? LinkedIn { get; set; }
	public string? YouTube { get; set; }
	public string? TikTok { get; set; }

	public string StartupId { get; set; }
	public Startup Startup { get; set; }
}