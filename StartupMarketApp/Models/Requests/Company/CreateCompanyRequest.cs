namespace StartupMarketApp.Models.Requests.Company;

public class CreateCompanyRequest
{
	public string CompanyName { get; set; }

	public string? CompanyWebsite { get; set; }

	public string? CompanyAddress { get; set; }

	public string InvestorId { get; set; }
}
