using Mapster;
using StartupMarketApp.Data.Entities;
using StartupMarketApp.Models.Requests.Company;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;
using StartupMarketApp.Repositories.Abstractions;
using StartupMarketApp.Services.Abstractions;

namespace StartupMarketApp.Services.Concretes;

public class CompanyService(ICompanyRepository companyRepository,IUserRepository userRepository) : ICompanyService
{
	private readonly ICompanyRepository _companyRepository = companyRepository;
	private readonly IUserRepository _userRepository = userRepository;


	public async Task<GetCompanyResponse?> GetByIdAsync(string id)
	{
		return (await _companyRepository.GetByIdAsync(id)).Adapt<GetCompanyResponse>();
	}

	public async Task CreateAsync(CreateCompanyRequest request)
	{
		if (request.InvestorId == null)
			throw new InvalidOperationException("InvestorId is required to create a company.");

		var investor = await _userRepository.GetByIdAsync(request.InvestorId);
		if (investor == null)
			throw new InvalidOperationException("Investor not found.");

		var company = request.Adapt<Company>();
		company.InvestorId = request.InvestorId; 

		await _companyRepository.AddAsync(company);
	}

	public async Task UpdateAsync(UpdateCompanyRequest request)
	{
		var company = await _companyRepository.GetByIdAsync(request.Id);
		if (company == null)
			throw new InvalidOperationException("Company not found.");

		if (company.InvestorId != request.InvestorId)
			throw new UnauthorizedAccessException("You do not have permission to update this company.");

		request.Adapt(company);

		await _companyRepository.UpdateAsync(company);
	}

	public async Task DeleteAsync(string id)
	{
		await _companyRepository.DeleteAsync(id);
	}	
}
