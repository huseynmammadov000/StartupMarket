using StartupMarketApp.DTOs;

namespace StartupMarketApp.Models.Responses.Get;

public class GetCategoryStartupEmployeeCountResponse
{
	public string Id { get; set; }
	public string Range { get; set; }

	public ICollection<StartupDto>? Startups { get; set; }
}
