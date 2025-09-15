
namespace StartupMarketApp.DTOs;

public class PortfolioDto
{
	public string InvestorId { get; set; }
	public ICollection<StartupDto>? Startups { get; set; }
}
