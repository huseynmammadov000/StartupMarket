using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Text;
using System;
using StartupMarketApp.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Repositories.Concretes;
using StartupMarketApp.Services.Abstractions;
using StartupMarketApp.Services.Concretes;
using StartupMarketApp.Configurations;
using StartupMarketApp.Providers;

namespace StartupMarketApp;

public static class DI
{
	public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
	{
		var key = Encoding.UTF8.GetBytes(configuration["JWT:Key"]!);

		services.AddAuthentication(options =>
		{
			options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
			options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
		})
		.AddJwtBearer(options =>
		{
			options.TokenValidationParameters = new TokenValidationParameters
			{
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidateLifetime = true,
				ValidateIssuerSigningKey = true,
				ValidIssuer = configuration["JWT:Issuer"],
				ValidAudience = configuration["JWT:Audience"],
				IssuerSigningKey = new SymmetricSecurityKey(key)
			};
		});

		services.AddAuthorization(options =>
		{
			options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
		});

		return services;
	}


	public static IServiceCollection AddDomainServicesAndRepositories(this IServiceCollection services, IConfiguration configuration)
	{
		//services.AddScoped<IUserProvider, UserProvider>();
		//services.AddScoped<ITokenService, TokenService>();
		//services.AddScoped<IPasswordService, PasswordService>();
		//services.AddScoped<IAuthService, AuthService>();
		//services.AddScoped<ICustomerService, CustomerService>();
		//services.AddScoped<ICheckoutService, CheckoutService>();
		//services.AddScoped<IProductService, ProductService>();
		//services.AddScoped<ICompanyService, CompanyService>();
		//services.AddScoped<IUserService, UserService>();
		//services.AddScoped<IMeetingService, MeetingService>();
		//services.AddScoped<IPushNotificationService, PushNotificationService>();
		//services.AddScoped<IHomeService, HomeService>();
		//services.AddScoped<IPersonalCompanyCategoryService, PersonalCompanyCategoryService>();

		services.AddScoped(typeof(IRepository<>), typeof(Repositories.Concretes.Repository<>));

		services.AddScoped<IUserProvider, UserProvider>();

		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<IUserService, UserService>();

		services.AddScoped<ITokenService, TokenService>();
		services.AddScoped<IPasswordService, PasswordService>();
		services.AddScoped<IAuthService, AuthService>();
		services.AddScoped<IProfileService, ProfileService>();

		services.AddScoped<ICompanyRepository, CompanyRepository>();
		services.AddScoped<ICompanyService, CompanyService>();

		services.AddScoped<IRadarRepository,RadarRepository>();
		services.AddScoped<IRadarService, RadarService>();

		services.AddScoped<IPortfolioRepository, PortfolioRepository>();
		services.AddScoped<IPortfolioService, PortfolioService>();

		services.AddScoped<INotificationRepository, NotificationRepository>();
		services.AddScoped<INotificationService, NotificationService>();

		services.AddScoped<IStartupRepository, StartupRepository>();
		services.AddScoped<IStartupService, StartupService>();

		services.AddScoped<ICategoryStartupEmployeeCountRepository, CategoryStartupEmployeeCountRepository>();
		services.AddScoped<ICategoryStartupEmployeeCountService, CategoryStartupEmployeeCountService>();

		services.AddScoped<ICategoryStartupPhaseRepository, CategoryStartupPhaseRepository>();
		services.AddScoped<ICategoryStartupPhaseService, CategoryStartupPhaseService>();

		services.AddScoped<ICategoryStartupSectorRepository, CategoryStartupSectorRepository>();
		services.AddScoped<ICategoryStartupSectorService, CategoryStartupSectorService>();

		services.AddScoped<INotificationRepository, NotificationRepository>();
		services.AddScoped<INotificationService,NotificationService>();

		services.AddScoped<ISocialMediaRepository, SocialMediaRepository>();
		services.AddScoped<ISocialMediaService, SocialMediaService>();

		//services.AddScoped<PushNotificationJob>();
		//services.AddScoped<HangfireScheduler>();



		var config = new AppConfig
		{
			Email = configuration.GetSection("Email").Value!,
			PublicKey = configuration.GetSection("PublicKey").Value!,
			PrivateKey = configuration.GetSection("PrivateKey").Value!
		};
		services.AddSingleton(config);

		return services;

	}

	//public static IServiceCollection AddHangfireService(this IServiceCollection services, IConfiguration configuration)
	//{
	//	var connectionString = configuration.GetConnectionString("Default");

	//	services.AddHangfire(configuration => configuration
	//				.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
	//				.UseSimpleAssemblyNameTypeSerializer()
	//				.UseRecommendedSerializerSettings()
	//				.UseSqlServerStorage(connectionString));

	//	services.AddHangfireServer();

	//	return services;
	//}
	public static IServiceCollection AddDbContext(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<StartupMarketAppDbContext>(op => op.UseSqlServer(configuration.GetConnectionString("Default"))
		.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking).EnableSensitiveDataLogging());

		return services;
	}


	#region Cors
	public static IServiceCollection AddCorsHandle(this IServiceCollection services)
	{
		services.AddCors(options =>
		{
			options.AddDefaultPolicy(builder =>
			{
				builder.SetIsOriginAllowedToAllowWildcardSubdomains()
					   .WithOrigins("http://localhost:5173", "http://localhost:5175", "http://localhost:5174")
					   .AllowAnyHeader()
					   .AllowAnyMethod()
					   .AllowCredentials();
			});
		});

		return services;
	}
	#endregion

}