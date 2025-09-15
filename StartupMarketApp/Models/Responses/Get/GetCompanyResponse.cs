namespace StartupMarketApp.Models.Responses.Get;

public class GetCompanyResponse
{
	public string Id { get; set; }
	public string CompanyName { get; set; }

	public string? CompanyWebsite { get; set; }

	public string? CompanyAddress { get; set; }

	public string InvestorId { get; set; }
}
