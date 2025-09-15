using StartupMarketApp.DTOs;

namespace StartupMarketApp.Models.Requests.Startup;

public class CreateStartupRequest
{
	public string StartupName { get; set; }

	public string? StartupSlogan { get; set; }

	public string? StartupDescription { get; set; }

	public string? CoverPhotoPath { get; set; }

	public string? LogoPath { get; set; }

	public string StartupAddress { get; set; }

	public DateTime StartupStartDate { get; set; }

	public string? StartupWebAddress { get; set; }

	public string? X {  get; set; }
	public string? Instagram {  get; set; }

	public string? TikTok { get; set; }

	public string? Linkedin { get; set; }
	public string? Facebook { get; set; }

	public string? Youtube { get; set; }

	public bool isActive { get; set; }


	public string CategoryStartupPhaseId { get; set; }

	public string CategoryStartupSectorId { get; set; }

	public string CategoryStartupEmployeeCountId { get; set; }

}
