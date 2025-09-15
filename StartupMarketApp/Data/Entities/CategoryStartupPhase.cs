namespace StartupMarketApp.Data.Entities;

public class CategoryStartupPhase : BaseEntity
{
	public string PhaseName { get; set; }

	public ICollection<Startup>? Startups { get; set; }
}
