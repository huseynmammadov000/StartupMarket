using StartupMarketApp.Models.Requests.Company;
using StartupMarketApp.Models.Responses.Create;
using StartupMarketApp.Models.Responses.Get;

namespace StartupMarketApp.Services.Abstractions;

public interface ICompanyService
{
	Task<GetCompanyResponse?> GetByIdAsync(string id);

	Task CreateAsync(CreateCompanyRequest request);

	Task UpdateAsync(UpdateCompanyRequest request);

	Task DeleteAsync(string id);

}
