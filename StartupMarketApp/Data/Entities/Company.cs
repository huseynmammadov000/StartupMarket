namespace StartupMarketApp.Data.Entities;

public class Company : BaseEntity
{
	public string CompanyName { get; set; }

	public string? CompanyWebsite { get; set; }

	public string? CompanyAddress { get; set; }

	public string InvestorId { get; set; }

	public Investor Investor { get; set; }

}
