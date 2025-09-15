namespace StartupMarketApp.DTOs;

public class CategoryStartupEmployeeCountDto
{
	public string Id { get; set; }
	public string Range { get; set; }

	public ICollection<StartupDto>? Startups { get; set; }
}
