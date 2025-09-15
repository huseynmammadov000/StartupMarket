namespace StartupMarketApp.Data.Entities;

public class Portfolio : BaseEntity
{
	public string InvestorId { get; set; }
	public Investor Investor { get; set; }
	public ICollection<Startup>? Startups { get; set; }
}
