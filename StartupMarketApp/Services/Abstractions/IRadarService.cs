using StartupMarketApp.Data.Entities;
using StartupMarketApp.Models.Responses.Get;

namespace StartupMarketApp.Services.Abstractions;

public interface IRadarService
{
	Task<GetRadarResponse> GetByIdWithStartupsAsync(string radarId);

	Task AddStartupToRadarAsync( string startupId);

	Task RemoveStartupToRadarAsync(string startupId);

	Task<bool> CheckRadarAsync(string startupId);
}
