namespace StartupMarketApp.Data.Entities;

public class CategoryStartupEmployeeCount : BaseEntity
{
	public string Range { get; set; } // For example: "1-10", "11-50", "51-200"

	public ICollection<Startup>? Startups { get; set; }

}
