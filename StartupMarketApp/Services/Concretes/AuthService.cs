using Mapster;
using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Data.Enums;
using StartupMarketApp.Models.Requests.Token;
using StartupMarketApp.Models.Requests.User;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;
using System.Security.Cryptography;

namespace StartupMarketApp.Services.Concretes;

public class AuthService(StartupMarketAppDbContext context, ITokenService tokenService, IPasswordService passwordService ,IUserRepository userRepository) : IAuthService
{
	private readonly StartupMarketAppDbContext _context = context;
	private readonly ITokenService _tokenService = tokenService;
	private readonly IPasswordService _passwordService = passwordService;
	private readonly IUserRepository _userRepository = userRepository;

	public async Task<TokenResponse> LoginAsync(LoginRequest request)
	{
		var users = await _userRepository.GetAllAsync();
		var user = users.FirstOrDefault(u => u.UserName == request.UsernameOrEmail || u.Email == request.UsernameOrEmail);

		if (user == null || !_passwordService.VerifyPassword(user.Password!, request.Password))
		{
			return null!; 
		}

		

		var accessToken = _tokenService.GenerateToken(user);
		var refreshToken = GenerateRefreshToken();

		user.RefreshToken = refreshToken;
		user.RefreshTokenExpiry = DateTime.Now.AddDays(7);

		_context.Entry(user).State = EntityState.Modified;
		await _context.SaveChangesAsync();

		return new TokenResponse
		{
			AccessToken = accessToken,
			RefreshToken = refreshToken
		};
	}


	public async Task<TokenResponse?> RefreshTokenAsync(RefreshTokenRequest request, string role)
	{
		var users = await _userRepository.GetAllAsync();
		var user = users.FirstOrDefault(u => u.RefreshToken == request.RefreshToken);

		if (user == null || user.Role.ToString().ToLower() != role.ToLower()) return null;
		if (user.RefreshTokenExpiry <= DateTime.Now)
		{
			user.RefreshToken = string.Empty;
			user.RefreshTokenExpiry = DateTime.MinValue;
			_context.Entry(user).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return null;
		}

		var newAccessToken = _tokenService.GenerateToken(user);
		var newRefreshToken = GenerateRefreshToken();

		user.RefreshToken = newRefreshToken;
		user.RefreshTokenExpiry = DateTime.Now.AddDays(1);
		_context.Entry(user).State = EntityState.Modified;
		await _context.SaveChangesAsync();

		return new TokenResponse
		{
			AccessToken = newAccessToken,
			RefreshToken = newRefreshToken
		};
	}

	public async Task<CreateUserResponse> RegisterAsync(CreateUserRequest request)
	{
		var existingUser = await _userRepository.GetAllAsync();
		if (existingUser.Any(u => u.UserName == request.UserName))
			throw new InvalidOperationException("Username is already taken.");
		if (existingUser.Any(u => u.Email == request.Email))
			throw new InvalidOperationException("Email is already registered.");

		if (!Enum.TryParse<Role>(request.Role, true, out var role))
			throw new InvalidOperationException("Invalid role specified.");

		var userId = Guid.NewGuid().ToString();
		User newUser;

		if (role == Role.Investor)
		{
			newUser = CreateInvestorUser(request, userId);
		}
		else
		{
			newUser = CreateEntrepreneurUser(request, userId);
		}

		await _userRepository.AddAsync(newUser);

		var newAccessToken = _tokenService.GenerateToken(newUser);
		var newRefreshToken = GenerateRefreshToken();

		newUser.RefreshToken = newRefreshToken;
		newUser.RefreshTokenExpiry = DateTime.Now.AddDays(1);
		_context.Entry(newUser).State = EntityState.Modified;
		await _context.SaveChangesAsync();
		return new CreateUserResponse
		{
			Id = newUser.Id ,
			AccessToken = newAccessToken ,
			RefreshToken = newRefreshToken ,
		};
	}

	private User CreateInvestorUser(CreateUserRequest request, string userId) 
	{
		var portfolioId = Guid.NewGuid().ToString();
		var radarId = Guid.NewGuid().ToString();

		var investor = new Investor()
		{
			Id = userId,
			FullName = request.FullName,
			UserName = request.UserName,
			Email = request.Email,
			PhoneNumber = request.PhoneNumber,
			Password = _passwordService.HashPassword(request.Password),
			ProfileUrl = null,
			Role = Role.Investor,
			PortfolioId = portfolioId,
			RadarId = radarId,
			Portfolio = new Portfolio
			{
				Id = portfolioId,
				InvestorId = userId,
			},
			Radar = new Radar
			{
				Id = radarId,
				InvestorId = userId
			}
		};

		if (!string.IsNullOrEmpty(request.CompanyName))
		{
			var companyId = Guid.NewGuid().ToString();
			investor.CompanyId = companyId;
			investor.Company = new Company
			{
				Id = companyId,
				CompanyName = request.CompanyName,
				CompanyAddress = request.CompanyAddress,
				CompanyWebsite = request.CompanyWebsite,
				InvestorId = investor.Id
			};
		}
		
		return investor;
	}

	private User CreateEntrepreneurUser(CreateUserRequest request, string userId)
	{
		return new Entrepreneur()
		{
			Id = userId,
			FullName = request.FullName,
			UserName = request.UserName,
			Email = request.Email,
			PhoneNumber = request.PhoneNumber,
			Password = _passwordService.HashPassword(request.Password),
			ProfileUrl = null,
			Role = Role.Entrepreneur
		};
	}



	private string GenerateRefreshToken()
	{
		var randomNumber = new byte[32];
		using var rng = RandomNumberGenerator.Create();
		rng.GetBytes(randomNumber);
		return Convert.ToBase64String(randomNumber);
	}
}
