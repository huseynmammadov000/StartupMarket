namespace StartupMarketApp.Models.Requests.Company;

public class UpdateCompanyRequest
{
	public string Id { get; set; }
	public string CompanyName { get; set; }

	public string? CompanyWebsite { get; set; }

	public string? CompanyAddress { get; set; }

	public string InvestorId { get; set; }
}
