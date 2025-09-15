using StartupMarketApp.Models.Requests.Password;
using StartupMarketApp.Models.Responses.Get;

namespace StartupMarketApp.Services.Abstractions;

public interface IProfileService
{
	Task UploadProfilePhoto(IFormFile photo);
	Task<ProfileInfoResponse> GetInfo();
	Task<bool> ChangePassword(PasswordChangeRequest request);
	Task DeleteProfilePhoto();
}
