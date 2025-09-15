
namespace StartupMarketApp.DTOs;

public class RadarDto
{
	public string Id { get; set; }
	public string InvestorId { get; set; }
	public ICollection<StartupDto>? Startups { get; set; }
}
