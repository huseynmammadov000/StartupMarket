using Microsoft.EntityFrameworkCore;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Data.Enums;

namespace StartupMarketApp.Data;

public class StartupMarketAppDbContext : DbContext
{
	public StartupMarketAppDbContext(DbContextOptions<StartupMarketAppDbContext> options) : base(options)
	{

	}

	public DbSet<CategoryStartupPhase> CategoryStartupPhases { get; set; }

	public DbSet<CategoryStartupSector> CategoryStartupSectors { get; set; }

	public DbSet<CategoryStartupEmployeeCount> CategoryStartupEmployeeCounts { get; set; }

	public DbSet<Company> Companies { get; set; }

	public DbSet<Entrepreneur> Entrepreneurs { get; set; }

	public DbSet<Investor> Investors { get; set; }

	public DbSet<Admin> Admins { get; set; }

	public DbSet<Portfolio> Portfolios { get; set; }

	public DbSet<Radar> Radars { get; set; }

	public DbSet<SocialMedia> SocialMedias { get; set; }

	public DbSet<Startup> Startups { get; set; }

	public DbSet<User> Users { get; set; }

	public DbSet<Notification> Notifications { get; set; }

	public DbSet<RadarStartup> RadarStartups { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Entrepreneur>()
		.ToTable("Entrepreneurs"); 

		modelBuilder.Entity<Investor>()
			.ToTable("Investors");

		modelBuilder.Entity<Admin>()
			.ToTable("Admins");



		modelBuilder.Entity<CategoryStartupEmployeeCount>()
			.HasMany(c => c.Startups)
			.WithOne(s => s.CategoryStartupEmployeeCount)
			.HasForeignKey(s => s.CategoryStartupEmployeeCountId);

		modelBuilder.Entity<CategoryStartupSector>()
			.HasMany(c => c.Startups)
			.WithOne(s => s.CategoryStartupSector)
			.HasForeignKey(s => s.CategoryStartupSectorId);

		modelBuilder.Entity<Company>()
			.HasOne(c => c.Investor)
			.WithOne(i => i.Company)
			.HasForeignKey<Company>(c => c.InvestorId); 

		modelBuilder.Entity<Entrepreneur>()
			.HasMany(e => e.Startups)
			.WithOne(s => s.Entrepreneur)
			.HasForeignKey(s=> s.EntrepreneurId);

		modelBuilder.Entity<Investor>()
			.HasOne(i => i.Portfolio)  
			.WithOne(p => p.Investor)  
			.HasForeignKey<Investor>(i => i.PortfolioId);  

		modelBuilder.Entity<Investor>()
			.HasOne(i => i.Radar)  
			.WithOne(r => r.Investor)  
			.HasForeignKey<Investor>(i => i.RadarId);  

		modelBuilder.Entity<Startup>()
			.HasOne(s => s.SocialMedia)
			.WithOne(sm => sm.Startup)
			.HasForeignKey<Startup>(s => s.SocialMediaId);

		modelBuilder.Entity<Portfolio>()
			.HasMany(p => p.Startups)
			.WithOne(s => s.Portfolio)
			.HasForeignKey(s => s.PortfolioId);


		modelBuilder.Entity<Radar>()
			.HasMany(r => r.Startups)
			.WithMany(s => s.Radars)
			.UsingEntity<RadarStartup>(
				j => j.HasOne(rs => rs.Startup).WithMany().HasForeignKey(rs => rs.StartupId),
				j => j.HasOne(rs => rs.Radar).WithMany().HasForeignKey(rs => rs.RadarId)
			);

		modelBuilder.Entity<RadarStartup>()
		   .HasKey(rs => new { rs.RadarId, rs.StartupId });

		base.OnModelCreating(modelBuilder);
	}

}
