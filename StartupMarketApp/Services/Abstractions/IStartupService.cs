using StartupMarketApp.Data.Entities;
using StartupMarketApp.Models.Requests.File;
using StartupMarketApp.Models.Requests.Startup;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Pagination;

namespace StartupMarketApp.Services.Abstractions;

public interface IStartupService
{
	Task<GetStartupResponse> GetByIdAsync(string id);

	Task<GetStartupResponse> GetByIdWithEntrepreneursAsync(string startupId);

	Task<List<GetStartupResponse>> GetAllAsync();

	Task<List<GetStartupResponse>> GetHomeStartups();

	Task<PaginatedListDto<GetPaginatedStartupResponse>> GetAllWithPaginationAsync(PaginationRequest request, List<string> selectedPhases, List<string> selectedSectors, List<string> selectedEmployeeCounts, string search = "all");

	Task<PaginatedListDto<GetPaginatedStartupResponse>> GetPortfolioStartupsAsync(PaginationRequest request, List<string> selectedPhases, List<string> selectedSectors, List<string> selectedEmployeeCounts, string search, string userId);

	Task<PaginatedListDto<GetPaginatedStartupResponse>> GetUserStartupsAsync(PaginationRequest request, string userId, string search,string status);

	Task<PaginatedListDto<GetPaginatedStartupResponse>> GetRadarStartupsAsync(PaginationRequest request, List<string> selectedPhases, List<string> selectedSectors, List<string> selectedEmployeeCounts, string search = "all");

	Task<BaseModelCreationResponse> CreateAsync(CreateStartupRequest request);

	Task UploadStartupCoverPhoto(IFormFile photo,string startupId);

	Task UploadFilesAsync(UploadFilesRequest request,string startupId);

	Task UpdateAsync(UpdateStartupRequest request);

	Task DeleteAsync(string id);
}
