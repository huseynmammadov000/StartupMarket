namespace StartupMarketApp.Data.Entities;

public class RadarStartup
{
	public string RadarId { get; set; }
	public Radar Radar { get; set; }

	public string StartupId { get; set; }
	public Startup Startup { get; set; }
}
