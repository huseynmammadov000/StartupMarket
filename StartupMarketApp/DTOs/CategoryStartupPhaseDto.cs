namespace StartupMarketApp.DTOs;

public class CategoryStartupPhaseDto
{
	public string Id { get; set; }

	public string PhaseName { get; set; }
	public ICollection<StartupDto>? Startups { get; set; }
}
