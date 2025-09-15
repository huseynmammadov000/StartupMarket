using StartupMarketApp.Models.Requests.Token;
using StartupMarketApp.Models.Requests.User;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;

namespace StartupMarketApp.Services.Abstractions;

public interface IAuthService
{
	Task<CreateUserResponse> RegisterAsync(CreateUserRequest request);
	Task<TokenResponse> LoginAsync(Models.Requests.User.LoginRequest request);
	Task<TokenResponse?> RefreshTokenAsync(RefreshTokenRequest request, string role);
}
