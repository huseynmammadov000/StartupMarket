namespace StartupMarketApp.DTOs;

public class CategoryStartupSectorDto
{
	public string Id { get; set; }
	public string SectorName { get; set; }

	public ICollection<StartupDto>? Startups { get; set; }
}
