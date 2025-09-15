using Mapster;
using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.DTOs;
using StartupMarketApp.Repositories.Abstractions;

namespace StartupMarketApp.Repositories.Concretes;

public class UserRepository : Repository<User>, IUserRepository
{
	private readonly StartupMarketAppDbContext _context;

	public UserRepository(StartupMarketAppDbContext context) : base(context)
	{
		_context = context;
	}

	public async Task<UserDto?> GetByEmailAsync(string email)
	{
		var user =  await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

		return user.Adapt<UserDto?>();
	}
}
