using Mapster;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Models.Requests.SocialMedia;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes;

public class SocialMediaService(ISocialMediaRepository socialMediaRepository) : ISocialMediaService
{
	private readonly ISocialMediaRepository _socialMediaRepository = socialMediaRepository;


	public async Task<GetSocialMediaResponse?> GetByIdAsync(string id)
	{
		return (await _socialMediaRepository.GetByIdAsync(id)).Adapt<GetSocialMediaResponse?>();
	}
	public async Task CreateAsync(CreateSocialMediaRequest request)
	{
		await _socialMediaRepository.AddAsync(request.Adapt<SocialMedia>());
	}
	public async Task UpdateAsync(UpdateSocialMediaRequest request)
	{
		await _socialMediaRepository.UpdateAsync(request.Adapt<SocialMedia>());
	}
}
