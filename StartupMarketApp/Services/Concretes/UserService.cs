using Mapster;
using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data.Enums;
using StartupMarketApp.Models.Requests.User;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Pagination;
using StartupMarketApp.Providers;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes;

public class UserService : IUserService
{
	private readonly IUserRepository _userRepository;
	private readonly IPasswordService _passwordService;
	private readonly IUserProvider _userProvider;

	public UserService(IUserRepository userRepository, IPasswordService passwordService, IUserProvider userProvider)
	{
		_userRepository = userRepository;
		_passwordService = passwordService;
		_userProvider = userProvider;
	}



	public async Task<GetUserResponse?> GetUserByIdAsync(string id)
	{
		return  (await _userRepository.GetByIdAsync(id)).Adapt<GetUserResponse>();
	}

	public async Task<IEnumerable<GetUserResponse?>> GetAllUsersAsync()
	{
		var users = await _userRepository.GetAllAsync();
		return users.Adapt<IEnumerable<GetUserResponse>>();
	}

	public async Task<GetUserResponse?> GetUserByEmailAsync(string email)
	{
		return (await _userRepository.GetByEmailAsync(email)).Adapt<GetUserResponse>();
	}

	public async Task UpdateUserAsync(UpdateUserRequest request)
	{
		var existingUser = await _userRepository.GetByIdAsync(request.Id);
		if (existingUser == null)
			throw new InvalidOperationException("User not found.");


		existingUser.Role = request.Role == "Entrepreneur" ? Role.Entrepreneur : Role.Investor;
		existingUser.Id = request.Id;
		existingUser.FullName = request.FullName;
		existingUser.UserName = request.UserName;
		existingUser.PhoneNumber = request.PhoneNumber;
		existingUser.Email = request.Email;



		await _userRepository.UpdateAsync(existingUser);
	}


	public async Task DeleteUserAsync(string id)
	{
		await _userRepository.DeleteAsync(id);
	}

	public async Task<PaginatedListDto<GetUserResponse?>> GetAllInvestorsAsync(PaginationRequest request)
	{
		var users = await _userRepository.GetAllAsync();

		// In-memory filtreleme
		var investorUsers = users.Where(u => u.Role == Role.Investor).ToList();

		var totalItems = investorUsers.Count; // Sayımı async yapmaya gerek yok

		var investors = investorUsers
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.ToList();

		var investorResponses = investors.Adapt<List<GetUserResponse>>();

		var paginationMeta = new PaginationMeta(request.Page, request.PageSize, totalItems);

		return new PaginatedListDto<GetUserResponse>(investorResponses, paginationMeta);
	}

	public Task<bool> CheckUserAsync(string userId)
	{
		var id = _userProvider.GetId();

		if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(id))
		{
			return Task.FromResult(false);
		}

		return Task.FromResult(userId == id); 
	}



}
