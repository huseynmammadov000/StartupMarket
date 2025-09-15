using StartupMarketApp.DTOs;

namespace StartupMarketApp.Models.Responses.Get;

public class GetCategoryStartupSectorResponse
{
	public string Id { get; set; }
	public string SectorName { get; set; }

	public ICollection<StartupDto>? Startups { get; set; }
}
