using StartupMarketApp.DTOs;

namespace StartupMarketApp.Models.Requests.Startup;

public class UpdateStartupRequest
{
	public string Id { get; set; }
	public string StartupName { get; set; }

	public string? StartupSlogan { get; set; }

	public string? StartupDescription { get; set; }

	public string? CoverPhotoPath { get; set; }

	public string? LogoPath { get; set; }

	public string StartupAddress { get; set; }

	public DateTime StartupStartDate { get; set; }

	public string? StartupWebAddress { get; set; }

	public string? SocialMediaId { get; set; }

	public List<string>? FilePaths { get; set; }


	public bool isActive { get; set; }


	public string CategoryStartupPhaseId { get; set; }


	public string CategoryStartupSectorId { get; set; }

	public string CategoryStartupEmployeeCountId { get; set; }

	public string EntrepreneurId { get; set; }

}
