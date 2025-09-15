using StartupMarketApp.Data.Entities;
using StartupMarketApp.DTOs;

namespace StartupMarketApp.Repositories.Abstractions;

public interface IUserRepository:IRepository<User>
{
	Task<UserDto?> GetByEmailAsync(string email);
}
