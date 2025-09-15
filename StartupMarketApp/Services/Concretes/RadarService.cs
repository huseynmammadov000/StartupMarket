using Mapster;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Data.Enums;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Providers;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes;

public class RadarService(IRadarRepository radarRepository, IStartupRepository startupRepository, IUserProvider userProvider, IUserRepository userRepository, StartupMarketAppDbContext dbContext, INotificationService notificationService) : IRadarService
{
	private readonly IRadarRepository _radarRepository = radarRepository;
	private readonly IStartupRepository _startupRepository = startupRepository;
	private readonly IUserProvider _userProvider = userProvider;
	private readonly IUserRepository _userRepository = userRepository;
	private readonly StartupMarketAppDbContext _dbContext = dbContext;
	private readonly INotificationService _notificationService = notificationService;

	public async Task AddStartupToRadarAsync(string startupId)
	{
		var userId = _userProvider.GetId();
		if (userId == null)
			throw new Exception("userId not found");

		var user = (Investor)await _userRepository.GetByIdAsync(userId);
		if (user == null)
			throw new Exception("user not found");

		var radar = await _radarRepository.GetByIdAsync(user.RadarId);
		if (radar == null)
			throw new InvalidOperationException("Radar not found.");

		var startup = await _startupRepository.GetByIdAsync(startupId);
		if (startup == null)
			throw new InvalidOperationException("Startup not found.");

		var existingRadarStartup = await _dbContext.RadarStartups
			.FirstOrDefaultAsync(rs => rs.RadarId == user.RadarId && rs.StartupId == startupId);

		if (existingRadarStartup != null)
			throw new InvalidOperationException("Startup is already in the radar.");

		var radarStartup = new RadarStartup
		{
			RadarId = user.RadarId,
			StartupId = startupId
		};

		await _dbContext.RadarStartups.AddAsync(radarStartup);
		await _dbContext.SaveChangesAsync();

		var message = $"Yatırımcı {user.FullName} {startup.StartupName} adlı startup'ı radarına ekledi.";
		var notificationType = NotificationType.RadarAdded;

	
		var entrepreneur = (Entrepreneur)await _userRepository.GetByIdAsync(startup.EntrepreneurId);
		if (entrepreneur == null)
		{
			Console.WriteLine($"Entrepreneur with ID {startup.EntrepreneurId} is not found.");
			return; 
		}

		if (userId == null || notificationType == null || startupId == null || message == null)
		{
			// Null olan parametreleri logluyoruz
			if (userId == null)
				Console.WriteLine("userId is null.");
			if (notificationType == null)
				Console.WriteLine("notificationType is null.");
			if (startupId == null)
				Console.WriteLine("startupId is null.");
			if (message == null)
				Console.WriteLine("message is null.");
			return;  // Parametrelerden biri null ise işlemi sonlandırıyoruz.
		}

		await _notificationService.SendNotification(
				userId,
			user.FullName,
			entrepreneur.Id,
			entrepreneur.FullName,

			notificationType,
			startupId,
			startup.StartupName,
			message
		);



	}


	public async Task<bool> CheckRadarAsync(string startupId)
	{
		var userId = _userProvider.GetId();

		if (userId == null)
			throw new Exception("userId not found");

		var user = (Investor)await _userRepository.GetByIdAsync(userId);

		if (user == null)
			throw new Exception("user not found");

		var radar = await _radarRepository.GetByIdAsync(user.RadarId);
		if (radar == null)
			throw new InvalidOperationException("Radar not found.");

		var isStartupInRadar = await _dbContext.RadarStartups
			.AnyAsync(rs => rs.RadarId == radar.Id && rs.StartupId == startupId);

		return isStartupInRadar;
	}


	public async Task<GetRadarResponse> GetByIdWithStartupsAsync(string radarId)
	{
		var radar = await _radarRepository.GetByIdWithStartupsAsync(radarId);

		return radar.Adapt<GetRadarResponse>();
	}

	public async Task RemoveStartupToRadarAsync(string startupId)
	{
		var userId = _userProvider.GetId();

		if (userId == null)
			throw new Exception("userId not found");

		var user = (Investor)await _userRepository.GetByIdAsync(userId);

		if (user == null)
			throw new Exception("user not found");

		var radar = await _radarRepository.GetByIdAsync(user.RadarId);
		if (radar == null)
			throw new InvalidOperationException("Radar not found.");

		// RadarStartup tablosundan ilgili ilişkiyi buluyoruz
		var radarStartup = await _dbContext.RadarStartups
			.FirstOrDefaultAsync(rs => rs.RadarId == radar.Id && rs.StartupId == startupId);

		if (radarStartup == null)
			throw new InvalidOperationException("Startup is not in the radar.");


		// RadarStartup ilişkisinden silme işlemi
		_dbContext.RadarStartups.Remove(radarStartup);
		await _dbContext.SaveChangesAsync();

		var startup = await _startupRepository.GetByIdAsync(startupId);
		if (startup == null)
			throw new InvalidOperationException("Startup not found.");


		var message = $"Yatırımcı {user.FullName} {startup.StartupName} adlı startup'ı radarından kaldirdi.";
		var notificationType = NotificationType.RadarRemoved;

		// Eğer sadece bir tane entrepreneur varsa, doğrudan ona bildirim gönder
		// Null kontrolü ekledik
		var entrepreneur = (Entrepreneur)await _userRepository.GetByIdAsync(startup.EntrepreneurId);
		if (entrepreneur == null)
		{
			Console.WriteLine($"Entrepreneur with ID {radarStartup.Startup.EntrepreneurId} is not found.");
			return;  // Entrepreneur bulunamadığında işlemi sonlandırıyoruz.
		}

		await _notificationService.SendNotification(
			userId,
			user.FullName,
			entrepreneur.Id,
			entrepreneur.FullName,

			notificationType,
			startupId,
			startup.StartupName,
			message
		);
	}

}
