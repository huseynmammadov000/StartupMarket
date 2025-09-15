namespace StartupMarketApp.Data.Entities;

public class Radar : BaseEntity
{
	public string InvestorId { get; set; }
	public Investor Investor { get; set; }
	public virtual ICollection<Startup>? Startups { get; set; }	
}
