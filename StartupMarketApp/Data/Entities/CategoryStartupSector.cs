namespace StartupMarketApp.Data.Entities;

public class CategoryStartupSector : BaseEntity
{
	public string SectorName { get; set; }
	public ICollection<Startup>? Startups { get; set; }
}
