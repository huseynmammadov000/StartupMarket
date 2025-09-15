
namespace StartupMarketApp.DTOs;

public class InvestorDto:UserDto
{
	public string PortfolioId { get; set; }

	public string? CompanyId { get; set; }

	public string RadarId { get; set; }
	
}
