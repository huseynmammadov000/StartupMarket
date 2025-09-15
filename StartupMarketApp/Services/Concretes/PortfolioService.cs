using Mapster;
using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Data.Enums;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Providers;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Repositories.Concretes;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes;

public class PortfolioService:IPortfolioService
{
	private readonly IPortfolioRepository _portfolioRepository;
	private readonly INotificationService _notificationService;
	private readonly IStartupRepository _startupRepository;
	private readonly IUserProvider _userProvider;
	private readonly IUserRepository _userRepository;
	private readonly StartupMarketAppDbContext _startupDbContext;

	public PortfolioService(IPortfolioRepository portfolioRepository,
							INotificationService notificationService,
							IStartupRepository startupRepository,
							IUserProvider userProvider,
							IUserRepository userRepository,
							StartupMarketAppDbContext startupDbContext)
	{
		_portfolioRepository = portfolioRepository;
		_notificationService = notificationService;
		_startupRepository = startupRepository;
		_userProvider = userProvider;
		_userRepository = userRepository;
		_startupDbContext = startupDbContext;
	}

	public async Task RequestToAddStartupAsync(string investorId, string startupId)
	{
		var startup = await _startupRepository.GetByIdWithEntrepreneursAsync(startupId);
		if (startup == null)
			throw new InvalidOperationException("Startup not found");

		
			var notification = new Notification
			{
				SenderId = investorId,
				ReceiverId =startup.EntrepreneurId,
				Type = NotificationType.PortfolioRequest,
				RelatedEntityId = startupId
			};

			//await _notificationService.SendNotificationAsync(notification);
		
	}

	public async Task<bool> ConfirmAddStartupAsync(string notificationId, bool isAccepted)
	{
		//var notificationAccepted = await _notificationService.RespondToNotificationAsync(notificationId, isAccepted);
		//if (!notificationAccepted) return false;

		//var startup = await _startupRepository.GetByIdAsync(notificationId.ToString());
		//if (startup == null)
		//	throw new InvalidOperationException("Startup not found");

		//var portfolio = await _portfolioRepository.GetByInvestorIdAsync(notificationId.ToString());
		//if (portfolio == null)
		//	throw new InvalidOperationException("Portfolio not found");

		//portfolio.Startups.Add(startup);
		//await _portfolioRepository.UpdateAsync(portfolio);
		return true;
	}

	public async Task<GetPortfolioResponse?> GetByIdAsync(string id)
	{
		return (await _portfolioRepository.GetByIdAsync(id)).Adapt<GetPortfolioResponse?>();
	}


	public async Task<bool> CheckPortfolioAsync(string startupId)
	{
		var userId = _userProvider.GetId();

		if (userId == null)
			throw new Exception("userId not found");

		var user = (Investor)await _userRepository.GetByIdAsync(userId);

		if (user == null)
			throw new Exception("user not found");

		var portfolio = await _portfolioRepository.GetByIdAsync(user.PortfolioId);
		if (portfolio == null)
			throw new InvalidOperationException("Portfolio not found.");

		var startup = portfolio?.Startups?.FirstOrDefault(s=> s.Id == startupId);

		if (startup is not null)
			return true;

		return false;
	}

	public async Task<string> CheckStartupInvestor(string startupId)
	{
		var startup = await _startupRepository.GetByIdAsync(startupId);

		if (startup is null)
			throw new InvalidOperationException();

		var userId = _userProvider.GetId();

		if (userId == null)
			throw new Exception("userId not found");

		var user = (Investor)await _userRepository.GetByIdAsync(userId);

		if (user == null)
			throw new Exception("user not found");

		if (startup.PortfolioId is not null)
		{
			if (startup.PortfolioId == user.PortfolioId)
				return "added";

			return "otherInvestor";
		}
		else return "idle";
	}
}
