
namespace StartupMarketApp.Models.Responses.Get;

public class GetSocialMediaResponse
{
	public string? Facebook { get; set; }
	public string? Twitter { get; set; }
	public string? Instagram { get; set; }
	public string? LinkedIn { get; set; }
	public string? YouTube { get; set; }
	public string? TikTok { get; set; }

	public string StartupId { get; set; }
}
