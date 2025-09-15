namespace StartupMarketApp.Data.Entities;

public class Investor:User
{
	public string PortfolioId { get; set; }
	public Portfolio Portfolio { get; set; }

	public string? CompanyId { get; set; }
	public Company? Company { get; set; }	

	public string RadarId { get; set; }
	public Radar Radar { get; set; }

}
