using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Models.Requests.Password;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Providers;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes;

public class ProfileService(StartupMarketAppDbContext dbContext, IUserProvider userProvider, IPasswordService passwordService, IUserRepository userRepository) : IProfileService
{
	private readonly IUserProvider _userProvider = userProvider;
	private readonly IPasswordService _passwordService = passwordService;
	private readonly IUserRepository _userRepository = userRepository;
	private readonly StartupMarketAppDbContext _dbContext = dbContext;


	public async Task UploadProfilePhoto(IFormFile photo)
	{
		if (photo == null || photo.Length == 0)
		{
			throw new ArgumentException("Photo is required.");
		}

		var userId = _userProvider.GetId();
		var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);

		var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";

		var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
		if (!Directory.Exists(uploadsFolder))
		{
			Directory.CreateDirectory(uploadsFolder);
		}

		var filePath = Path.Combine(uploadsFolder, fileName);

		using (var stream = new FileStream(filePath, FileMode.Create))
		{
			await photo.CopyToAsync(stream);
		}

		user!.ProfileUrl = fileName;

		_dbContext.Users.Update(user);
		await _dbContext.SaveChangesAsync();
	}

	public async Task<bool> ChangePassword(PasswordChangeRequest request)
	{
		if (request is null) throw new ArgumentNullException(nameof(request));

		var userId = _userProvider.GetId();
		var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
		if (user is null) throw new ArgumentNullException(nameof(user));

		var hashedPassword = _passwordService.HashPassword(request.CurrentPassword);
		if (user.Password != hashedPassword) return false;

		if (request.NewPassword != request.PasswordConfirm) throw new InvalidOperationException();

		user.Password = _passwordService.HashPassword(request.NewPassword);
		_dbContext.Update(user);
		await _dbContext.SaveChangesAsync();

		return true;
	}

	public async Task<ProfileInfoResponse> GetInfo()
	{
		var userId = _userProvider.GetId();
		var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
		if (user is null) throw new ArgumentNullException(nameof(user));

		string companyId = null;
		string companyName = null;
		string companyAddress = null;
		string companyWebsite = null;

		if (user.Role == Data.Enums.Role.Investor)
		{
			var investor = await _dbContext.Investors.FirstOrDefaultAsync(i => i.Id == userId);
			if (investor is null) throw new ArgumentNullException(nameof(investor));

			var company = await _dbContext.Companies.FirstOrDefaultAsync(c => c.Id == investor.CompanyId);

			if (company is not null)
			{
				companyId = company.Id;
				companyName = company.CompanyName;
				companyAddress = company.CompanyAddress;
				companyWebsite = company.CompanyWebsite;
			}

		}

		var response = new ProfileInfoResponse()
		{
			Id = userId,
			FullName = user.FullName,
			UserName = user.UserName,
			PhoneNumber = user.PhoneNumber,
			Email = user.Email,
			ProfileUrl = user.ProfileUrl,
			CompanyId = companyId,
			CompanyName = companyName,
			CompanyAddress = companyAddress,
			CompanyWebsite = companyWebsite,
			Role = user.Role.ToString()
		};

		return response;
	}

	public async Task DeleteProfilePhoto()
	{
		var userId = _userProvider.GetId();
		var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);

		user.ProfileUrl = null;


		_userRepository.UpdateAsync(user);
		await _dbContext.SaveChangesAsync();


	}
}
