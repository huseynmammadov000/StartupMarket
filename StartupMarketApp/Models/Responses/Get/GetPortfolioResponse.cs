using StartupMarketApp.DTOs;

namespace StartupMarketApp.Models.Responses.Get;

public class GetPortfolioResponse
{
	public string InvestorId { get; set; }
	public ICollection<StartupDto>? Startups { get; set; }
}
