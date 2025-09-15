namespace StartupMarketApp.Data.Entities;

public class Startup : BaseEntity
{
	public string StartupName { get; set; }
	 
	public string? StartupSlogan { get; set; }

	public string? StartupDescription { get; set; }

	public string? CoverPhotoPath { get; set; }  

	public string? LogoPath { get; set; }

	public string StartupAddress { get; set; }

	public DateTime StartupStartDate { get; set; }

	public string? StartupWebAddress { get; set; }

	public string? SocialMediaId { get; set; }

	public SocialMedia? SocialMedia { get; set; }

	public List<string>? FilePaths { get; set; }


	public bool isActive { get; set; }


	public string CategoryStartupPhaseId { get; set; }
	public CategoryStartupPhase CategoryStartupPhase { get; set; }


	public string CategoryStartupSectorId { get; set; }
	public CategoryStartupSector CategoryStartupSector { get; set; }

	public string CategoryStartupEmployeeCountId { get; set; }
	public CategoryStartupEmployeeCount CategoryStartupEmployeeCount { get; set; }

	public Entrepreneur Entrepreneur	{ get; set; }
	public string EntrepreneurId { get; set; }


	public string? PortfolioId { get; set; }
	public Portfolio? Portfolio { get; set; }

	public ICollection<Radar>? Radars { get; set; }

}
