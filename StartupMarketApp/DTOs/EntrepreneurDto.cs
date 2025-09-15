using StartupMarketApp.Data.Entities;

namespace StartupMarketApp.DTOs;

public class EntrepreneurDto:UserDto
{
	public string Id { get; set; }
	public virtual ICollection<StartupDto>? Startups { get; set; }
}
