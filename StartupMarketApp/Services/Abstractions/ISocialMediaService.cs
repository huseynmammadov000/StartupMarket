using StartupMarketApp.Models.Requests.SocialMedia;
using StartupMarketApp.Models.Responses.Get;

namespace StartupMarketApp.Services.Abstractions;

public interface ISocialMediaService
{
	Task<GetSocialMediaResponse?> GetByIdAsync(string id);

	Task CreateAsync(CreateSocialMediaRequest request);

	Task UpdateAsync(UpdateSocialMediaRequest request);
}
