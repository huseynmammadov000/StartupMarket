using StartupMarketApp.DTOs;

namespace StartupMarketApp.Models.Responses.Get;

public class GetCategoryStartupPhaseResponse
{
	public string Id { get; set; }
	public string PhaseName { get; set; }

	public ICollection<StartupDto>? Startups { get; set; }
}
