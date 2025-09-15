using StartupMarketApp.Data.Entities;
using StartupMarketApp.DTOs;
using StartupMarketApp.Models.Requests.User;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Pagination;

namespace StartupMarketApp.Services.Abstractions;

public interface IUserService
{
	Task<GetUserResponse?> GetUserByIdAsync(string id);

	Task<GetUserResponse?> GetUserByEmailAsync(string email);
	Task<bool> CheckUserAsync(string userId);

	Task UpdateUserAsync(UpdateUserRequest request);

	Task DeleteUserAsync(string id);

	Task<IEnumerable<GetUserResponse?>> GetAllUsersAsync();

	Task<PaginatedListDto<GetUserResponse?>> GetAllInvestorsAsync(PaginationRequest request);

	
}
