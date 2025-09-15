using StartupMarketApp.Data.Entities;
using StartupMarketApp.DTOs;

namespace StartupMarketApp.Repositories.Abstractions;

public interface IRadarRepository:IRepository<Radar>
{
	Task<RadarDto> GetByIdWithStartupsAsync(string radarId);
}
