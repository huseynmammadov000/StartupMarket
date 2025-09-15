namespace StartupMarketApp.Data.Entities;

public class Entrepreneur:User
{
	public virtual ICollection<Startup>? Startups { get; set; }
}
