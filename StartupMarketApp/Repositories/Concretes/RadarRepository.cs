using Mapster;
using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.DTOs;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes;

public class RadarRepository : Repository<Radar>, IRadarRepository
{
	private readonly StartupMarketAppDbContext _context;
	public RadarRepository(StartupMarketAppDbContext context) : base(context)
	{
		_context = context;
	}

	public async Task<RadarDto> GetByIdWithStartupsAsync(string radarId)
	{
		var radar =  await _context.Radars
		   .Include(r => r.Startups)
		   .FirstOrDefaultAsync(r => r.Id == radarId);

		return radar.Adapt<RadarDto>();
	}
}
