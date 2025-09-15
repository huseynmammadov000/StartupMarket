using Mapster;
using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.DTOs;
using StartupMarketApp.Models.Requests.File;
using StartupMarketApp.Models.Requests.Startup;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Pagination;
using StartupMarketApp.Providers;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace StartupMarketApp.Services.Concretes;

public class StartupService(IStartupRepository startupRepository, ISocialMediaRepository socialMediaRepository, IUserProvider userProvider, IUserRepository userRepository, StartupMarketAppDbContext context) : IStartupService
{
	private readonly IStartupRepository _startupRepository = startupRepository;
	private readonly ISocialMediaRepository _socialMediaRepository = socialMediaRepository;
	private readonly IUserProvider _userProvider = userProvider;
	private readonly IUserRepository _userRepository = userRepository;
	private readonly StartupMarketAppDbContext _context = context;

	public async Task<GetStartupResponse> GetByIdAsync(string id)
	{
		var startup = await _startupRepository.GetByIdAsync(id);

		if (startup == null)
		{
			throw new Exception($"Startup with ID {id} not found.");
		}
		var entrepreneur = await _userRepository.GetByIdAsync(startup.EntrepreneurId);

		if (entrepreneur == null)
		{
			throw new Exception($"Entrepreneur with ID {startup.EntrepreneurId} not found.");
		}

		return new GetStartupResponse
		{
			Id = startup.Id,
			StartupName = startup.StartupName,
			StartupSlogan = startup.StartupSlogan,
			StartupDescription = startup.StartupDescription,
			CoverPhotoPath = startup.CoverPhotoPath,
			LogoPath = startup.LogoPath,
			StartupAddress = startup.StartupAddress,
			StartupStartDate = startup.StartupStartDate,
			StartupWebAddress = startup.StartupWebAddress,
			SocialMediaId = startup.SocialMediaId,
			PortfolioId = startup.PortfolioId,
			FilePaths = startup.FilePaths,
			isActive = startup.isActive,
			CategoryStartupPhaseId = startup.CategoryStartupPhaseId,
			CategoryStartupPhase = new CategoryStartupPhaseDto
			{
				Id = startup.CategoryStartupPhase.Id,
				PhaseName = startup.CategoryStartupPhase.PhaseName
			},
			CategoryStartupSectorId = startup.CategoryStartupSectorId,
			CategoryStartupSector = new CategoryStartupSectorDto
			{
				Id = startup.CategoryStartupSector.Id,
				SectorName = startup.CategoryStartupSector.SectorName
			},
			CategoryStartupEmployeeCountId = startup.CategoryStartupEmployeeCountId,
			CategoryStartupEmployeeCount = new CategoryStartupEmployeeCountDto
			{
				Id = startup.CategoryStartupEmployeeCount.Id,
				Range = startup.CategoryStartupEmployeeCount.Range
			},
			EntrepreneurId = startup.EntrepreneurId,
			Entrepreneur = new EntrepreneurDto
			{
				Id = entrepreneur.Id,
				FullName = entrepreneur.FullName,
				ProfileUrl = entrepreneur.ProfileUrl,

			},
			SocialMedia = new SocialMediaDto
			{
				LinkedIn = startup.SocialMedia.LinkedIn,
				YouTube = startup.SocialMedia.YouTube,
				Facebook = startup.SocialMedia.Facebook,
				TikTok = startup.SocialMedia.TikTok,
				Twitter = startup.SocialMedia.Twitter,
				Instagram = startup.SocialMedia.Instagram,
			}
		};
	}

	public async Task<GetStartupResponse> GetByIdWithEntrepreneursAsync(string startupId)
	{
		var result = await _startupRepository.GetByIdWithEntrepreneursAsync(startupId);

		return result.Adapt<GetStartupResponse>();
	}

	public async Task<List<GetStartupResponse>> GetAllAsync()
	{
		var startups = await _startupRepository.GetAllAsync();

		var startupResponses = new List<GetStartupResponse>();

		foreach (var startup in startups)
		{
			var entrepreneur = await _userRepository.GetByIdAsync(startup.EntrepreneurId);

			if (entrepreneur == null)
			{
				throw new Exception($"Entrepreneur with ID {startup.EntrepreneurId} not found.");
			}

			var response = new GetStartupResponse
			{
				Id = startup.Id,
				StartupName = startup.StartupName,
				StartupSlogan = startup.StartupSlogan,
				StartupDescription = startup.StartupDescription,
				CoverPhotoPath = startup.CoverPhotoPath,
				LogoPath = startup.LogoPath,
				StartupAddress = startup.StartupAddress,
				StartupStartDate = startup.StartupStartDate,
				PortfolioId = startup.PortfolioId,
				StartupWebAddress = startup.StartupWebAddress,
				SocialMediaId = startup.SocialMediaId,
				FilePaths = startup.FilePaths,
				isActive = startup.isActive,
				EntrepreneurId = startup.EntrepreneurId,
				Entrepreneur = new EntrepreneurDto
				{
					Id = entrepreneur.Id,
					FullName = entrepreneur.FullName,
					ProfileUrl = entrepreneur.ProfileUrl,
				},

			};

			startupResponses.Add(response);
		}

		return startupResponses;
	}
	public async Task<PaginatedListDto<GetPaginatedStartupResponse>> GetAllWithPaginationAsync(PaginationRequest request, List<string> selectedPhases, List<string> selectedSectors, List<string> selectedEmployeeCounts, string search)
	{
		var query = _context.Startups
			.Where(s => s.isActive == true)
			.AsQueryable();

		if (selectedPhases != null && selectedPhases.Any())
		{
			query = query.Where(s => selectedPhases.Contains(s.CategoryStartupPhase.PhaseName.ToString()));
		}

		if (selectedSectors != null && selectedSectors.Any())
		{
			query = query.Where(s => selectedSectors.Contains(s.CategoryStartupSector.SectorName.ToString()));
		}


		if (selectedEmployeeCounts != null && selectedEmployeeCounts.Any())
		{
			query = query.Where(s => selectedEmployeeCounts.Contains(s.CategoryStartupEmployeeCount.Range.ToString()));
		}

		if (!string.IsNullOrEmpty(search) && search != "all")
		{
			search = search.ToLower();
			query = query.Where(s =>
				s.StartupName.ToLower().Contains(search) ||
				s.StartupSlogan.ToLower().Contains(search) ||
				s.Entrepreneur.FullName.ToLower().Contains(search));
		}

		var totalItems = await query.CountAsync();

		var startups = await query
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.ToListAsync();

		var startupResponses = new List<GetPaginatedStartupResponse>();

		foreach (var startup in startups)
		{
			var entrepreneur = await _userRepository.GetByIdAsync(startup.EntrepreneurId);

			if (entrepreneur == null)
			{
				throw new Exception($"Entrepreneur with ID {startup.EntrepreneurId} not found.");
			}

			var response = new GetPaginatedStartupResponse
			{
				Id = startup.Id,
				StartupName = startup.StartupName,
				StartupSlogan = startup.StartupSlogan,
				StartupDescription = startup.StartupDescription,
				CoverPhotoPath = startup.CoverPhotoPath,
				LogoPath = startup.LogoPath,
				StartupAddress = startup.StartupAddress,
				StartupStartDate = startup.StartupStartDate,
				StartupWebAddress = startup.StartupWebAddress,
				SocialMediaId = startup.SocialMediaId,
				FilePaths = startup.FilePaths,
				isActive = startup.isActive,
				EntrepreneurId = startup.EntrepreneurId,
				Entrepreneur = new EntrepreneurDto
				{
					Id = entrepreneur.Id,
					FullName = entrepreneur.FullName,
					ProfileUrl = entrepreneur.ProfileUrl,
				},
			};

			startupResponses.Add(response);
		}

		var paginationMeta = new PaginationMeta(request.Page, request.PageSize, totalItems);

		return new PaginatedListDto<GetPaginatedStartupResponse>(startupResponses, paginationMeta);
	}



	public async Task<BaseModelCreationResponse> CreateAsync(CreateStartupRequest request)
	{

		var startup = request.Adapt<Startup>();

		var userId = _userProvider.GetId();

		if (userId == null)
		{
			throw new ArgumentNullException(nameof(userId));
		}

		startup.EntrepreneurId = userId;

		var socialMedia = new SocialMedia()
		{
			Id = Guid.NewGuid().ToString(),
			Twitter = request.X,
			Instagram = request.Instagram,
			TikTok = request.TikTok,
			YouTube = request.Youtube,
			Facebook = request.Facebook,
			LinkedIn = request.Linkedin,
			StartupId = startup.Id,
		};

		await _socialMediaRepository.AddAsync(socialMedia);


		startup.SocialMediaId = socialMedia.Id;

		await _startupRepository.AddAsync(startup);




		var response = new BaseModelCreationResponse()
		{
			Id = startup.Id,
		};

		return response;
	}

	public async Task UpdateAsync(UpdateStartupRequest request)
	{
		var startup = request.Adapt<Startup>();

		await _startupRepository.UpdateAsync(startup);
	}

	public async Task DeleteAsync(string id)
	{
		await _startupRepository.DeleteAsync(id);
	}

	public async Task UploadStartupCoverPhoto(IFormFile photo, string startupId)
	{
		var startup = await _startupRepository.GetByIdAsync(startupId);

		if (startup == null)
		{
			throw new ArgumentException("Startup not found.");
		}

		if (photo == null || photo.Length == 0)
		{
			throw new ArgumentException("Photo is required.");
		}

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

		startup!.CoverPhotoPath = fileName;

		await _startupRepository.UpdateAsync(startup);
	}

	public async Task UploadFilesAsync(UploadFilesRequest request, string startupId)
	{
		var startup = await _startupRepository.GetByIdAsync(startupId);

		if (startup == null)
		{

			throw new Exception("Startup not found");
		}

		startup.FilePaths ??= [];

		var filesToDelete = startup.FilePaths
		   .Where(filePath => !request.PrevFiles.Contains(filePath))
		   .ToList();

		foreach (var filePath in filesToDelete)
		{
			string fullPath = Path.Combine("uploads", filePath);
			if (File.Exists(fullPath))
			{
				File.Delete(fullPath);
			}
		}

		// Update assignment's FilePaths to only include PrevFiles
		startup.FilePaths = startup.FilePaths
			.Where(path => request.PrevFiles.Contains(path))
			.ToList();
		var uploadedFilePaths = new List<string>();


		if (request.Files != null && request.Files.Count != 0)
		{
			foreach (var file in request.Files)
			{
				if (file == null || file.Length == 0) continue; // Skip invalid files

				// Generate unique file name and ensure directory exists
				var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
				var filePath = Path.Combine("uploads", uniqueFileName);
				var uploadDirectory = Path.GetDirectoryName(filePath);

				if (!Directory.Exists(uploadDirectory))
				{
					Directory.CreateDirectory(uploadDirectory!);
				}

				using (var stream = new FileStream(filePath, FileMode.Create))
				{
					await file.CopyToAsync(stream);
				}

				uploadedFilePaths.Add(uniqueFileName);
			}
		}
		startup.FilePaths.AddRange(uploadedFilePaths);

		await _startupRepository.UpdateAsync(startup);

	}

	public async Task<PaginatedListDto<GetPaginatedStartupResponse>> GetPortfolioStartupsAsync(PaginationRequest request, List<string> selectedPhases, List<string> selectedSectors, List<string> selectedEmployeeCounts, string search, string userId)
	{
		Investor user = (Investor)await _userRepository.GetByIdAsync(userId);

		if (user == null)
		{
			throw new Exception("Investor not found");
		}

		var query = _context.Startups
			.Where(s => s.PortfolioId == user.PortfolioId)
			.Where(s => s.isActive == true)
			.AsQueryable();

		if (selectedPhases != null && selectedPhases.Any())
		{
			query = query.Where(s => selectedPhases.Contains(s.CategoryStartupPhase.PhaseName.ToString()));
		}

		if (selectedSectors != null && selectedSectors.Any())
		{
			query = query.Where(s => selectedSectors.Contains(s.CategoryStartupSector.SectorName.ToString()));
		}


		if (selectedEmployeeCounts != null && selectedEmployeeCounts.Any())
		{
			query = query.Where(s => selectedEmployeeCounts.Contains(s.CategoryStartupEmployeeCount.Range.ToString()));
		}

		if (!string.IsNullOrEmpty(search) && search != "all")
		{
			search = search.ToLower();
			query = query.Where(s =>
				s.StartupName.ToLower().Contains(search) ||
				s.StartupSlogan.ToLower().Contains(search) ||
				s.Entrepreneur.FullName.ToLower().Contains(search));
		}

		var totalItems = await query.CountAsync();

		var startups = await query
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.ToListAsync();

		var startupResponses = new List<GetPaginatedStartupResponse>();

		foreach (var startup in startups)
		{
			var entrepreneur = await _userRepository.GetByIdAsync(startup.EntrepreneurId);

			if (entrepreneur == null)
			{
				throw new Exception($"Entrepreneur with ID {startup.EntrepreneurId} not found.");
			}

			var response = new GetPaginatedStartupResponse
			{
				Id = startup.Id,
				StartupName = startup.StartupName,
				StartupSlogan = startup.StartupSlogan,
				StartupDescription = startup.StartupDescription,
				CoverPhotoPath = startup.CoverPhotoPath,
				LogoPath = startup.LogoPath,
				StartupAddress = startup.StartupAddress,
				StartupStartDate = startup.StartupStartDate,
				StartupWebAddress = startup.StartupWebAddress,
				SocialMediaId = startup.SocialMediaId,
				FilePaths = startup.FilePaths,
				isActive = startup.isActive,
				EntrepreneurId = startup.EntrepreneurId,
				Entrepreneur = new EntrepreneurDto
				{
					Id = entrepreneur.Id,
					FullName = entrepreneur.FullName,
					ProfileUrl = entrepreneur.ProfileUrl,
				},
			};

			startupResponses.Add(response);
		}

		var paginationMeta = new PaginationMeta(request.Page, request.PageSize, totalItems);

		return new PaginatedListDto<GetPaginatedStartupResponse>(startupResponses, paginationMeta);
	}

	public async Task<PaginatedListDto<GetPaginatedStartupResponse>> GetUserStartupsAsync(PaginationRequest request, string userId, string search = "all", string status = "2")
	{
		IQueryable<Startup> query;


		if (status != null && status == "2")
		{
			query = _context.Startups
		   .Where(s => s.EntrepreneurId == userId)
		   .Where(s => s.isActive == true)
		   .AsQueryable();
		}
		else if (status != null && status == "3")
		{
			query = _context.Startups
	   .Where(s => s.EntrepreneurId == userId)
	   .Where(s => s.isActive == false)
	   .AsQueryable();
		}
		else
		{
			query = _context.Startups
		   .Where(s => s.EntrepreneurId == userId)
		   .AsQueryable();
		}


		if (!string.IsNullOrEmpty(search) && search != "all")
		{
			search = search.ToLower();
			query = query.Where(s =>
				s.StartupName.ToLower().Contains(search) ||
				s.StartupSlogan.ToLower().Contains(search) ||
				s.Entrepreneur.FullName.ToLower().Contains(search));
		}

		var totalItems = await query.CountAsync();

		var startups = await query
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.ToListAsync();
		var startupResponses = new List<GetPaginatedStartupResponse>();

		foreach (var startup in startups)
		{
			var entrepreneur = await _userRepository.GetByIdAsync(startup.EntrepreneurId);

			if (entrepreneur == null)
			{
				throw new Exception($"Entrepreneur with ID {startup.EntrepreneurId} not found.");
			}

			var response = new GetPaginatedStartupResponse
			{
				Id = startup.Id,
				StartupName = startup.StartupName,
				StartupSlogan = startup.StartupSlogan,
				StartupDescription = startup.StartupDescription,
				CoverPhotoPath = startup.CoverPhotoPath,
				LogoPath = startup.LogoPath,
				StartupAddress = startup.StartupAddress,
				StartupStartDate = startup.StartupStartDate,
				StartupWebAddress = startup.StartupWebAddress,
				SocialMediaId = startup.SocialMediaId,
				FilePaths = startup.FilePaths,
				isActive = startup.isActive,
				EntrepreneurId = startup.EntrepreneurId,
				Entrepreneur = new EntrepreneurDto
				{
					Id = entrepreneur.Id,
					FullName = entrepreneur.FullName,
					ProfileUrl = entrepreneur.ProfileUrl,
				},
			};

			startupResponses.Add(response);
		}

		var paginationMeta = new PaginationMeta(request.Page, request.PageSize, totalItems);

		return new PaginatedListDto<GetPaginatedStartupResponse>(startupResponses, paginationMeta);
	}

	public async Task<PaginatedListDto<GetPaginatedStartupResponse>> GetRadarStartupsAsync(PaginationRequest request, List<string> selectedPhases, List<string> selectedSectors, List<string> selectedEmployeeCounts, string search)
	{
		var investorId = _userProvider.GetId();

		Investor investor = (Investor)await _userRepository.GetByIdAsync(investorId);

		if (investor == null)
		{
			throw new Exception($"Investor not found.");
		}

		var query = _context.Startups
		.OrderByDescending(s => s.CreatedTime)
		.Where(s => s.Radars.Any(r => r.Id == investor.RadarId))
		.Where(s => s.isActive == true)
		.AsQueryable();

		if (selectedPhases != null && selectedPhases.Any())
		{
			query = query.Where(s => selectedPhases.Contains(s.CategoryStartupPhase.PhaseName.ToString()));
		}

		if (selectedSectors != null && selectedSectors.Any())
		{
			query = query.Where(s => selectedSectors.Contains(s.CategoryStartupSector.SectorName.ToString()));
		}


		if (selectedEmployeeCounts != null && selectedEmployeeCounts.Any())
		{
			query = query.Where(s => selectedEmployeeCounts.Contains(s.CategoryStartupEmployeeCount.Range.ToString()));
		}

		if (!string.IsNullOrEmpty(search) && search != "all")
		{
			search = search.ToLower();
			query = query.Where(s =>
				s.StartupName.ToLower().Contains(search) ||
				s.StartupSlogan.ToLower().Contains(search) ||
				s.Entrepreneur.FullName.ToLower().Contains(search));
		}





		var totalItems = await query.CountAsync();

		var startups = await query
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.ToListAsync();

		var startupResponses = new List<GetPaginatedStartupResponse>();

		foreach (var startup in startups)
		{
			var entrepreneur = await _userRepository.GetByIdAsync(startup.EntrepreneurId);

			if (entrepreneur == null)
			{
				throw new Exception($"Radar not found.");
			}

			var response = new GetPaginatedStartupResponse
			{
				Id = startup.Id,
				StartupName = startup.StartupName,
				StartupSlogan = startup.StartupSlogan,
				StartupDescription = startup.StartupDescription,
				CoverPhotoPath = startup.CoverPhotoPath,
				LogoPath = startup.LogoPath,
				StartupAddress = startup.StartupAddress,
				StartupStartDate = startup.StartupStartDate,
				StartupWebAddress = startup.StartupWebAddress,
				SocialMediaId = startup.SocialMediaId,
				FilePaths = startup.FilePaths,
				isActive = startup.isActive,
				EntrepreneurId = startup.EntrepreneurId,
				Entrepreneur = new EntrepreneurDto
				{
					Id = entrepreneur.Id,
					FullName = entrepreneur.FullName,
					ProfileUrl = entrepreneur.ProfileUrl,
				},
			};

			startupResponses.Add(response);
		}

		var paginationMeta = new PaginationMeta(request.Page, request.PageSize, totalItems);

		return new PaginatedListDto<GetPaginatedStartupResponse>(startupResponses, paginationMeta);
	}

	public async Task<List<GetStartupResponse>> GetHomeStartups()
	{
		var startups = await _startupRepository.GetAllAsync();

		var latestStartups = startups
			.OrderByDescending(s => s.CreatedTime) 
			.Take(3)
			.ToList();

		var startupResponses = new List<GetStartupResponse>();

		foreach (var startup in latestStartups)
		{
			var entrepreneur = await _userRepository.GetByIdAsync(startup.EntrepreneurId);

			if (entrepreneur == null)
			{
				throw new Exception($"Entrepreneur with ID {startup.EntrepreneurId} not found.");
			}

			var response = new GetStartupResponse
			{
				Id = startup.Id,
				StartupName = startup.StartupName,
				StartupSlogan = startup.StartupSlogan,
				StartupDescription = startup.StartupDescription,
				CoverPhotoPath = startup.CoverPhotoPath,
				LogoPath = startup.LogoPath,
				StartupAddress = startup.StartupAddress,
				StartupStartDate = startup.StartupStartDate,
				PortfolioId = startup.PortfolioId,
				StartupWebAddress = startup.StartupWebAddress,
				SocialMediaId = startup.SocialMediaId,
				FilePaths = startup.FilePaths,
				isActive = startup.isActive,
				EntrepreneurId = startup.EntrepreneurId,
				Entrepreneur = new EntrepreneurDto
				{
					Id = entrepreneur.Id,
					FullName = entrepreneur.FullName,
					ProfileUrl = entrepreneur.ProfileUrl,
				},
			};

			startupResponses.Add(response);
		}

		return startupResponses;
	}

}
