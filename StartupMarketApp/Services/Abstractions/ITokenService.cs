using StartupMarketApp.Data.Entities;

namespace StartupMarketApp.Services.Abstractions;

public interface ITokenService
{
	string GenerateToken(User user);
}
