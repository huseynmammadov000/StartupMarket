using StartupMarketApp.Data.Entities;
using StartupMarketApp.DTOs;

namespace StartupMarketApp.Models.Responses.Get;

public class GetRadarResponse
{
	public string InvestorId { get; set; }
	public virtual ICollection<StartupDto>? Startups { get; set; }
}
