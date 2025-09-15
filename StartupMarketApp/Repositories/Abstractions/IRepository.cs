namespace StartupMarketApp.Repositories.Abstractions;

public interface IRepository<T> where T : class
{
	Task AddAsync(T entity);

	Task<T?> GetByIdAsync(string id);

	Task<IEnumerable<T>> GetAllAsync();

	Task UpdateAsync(T entity);

	Task DeleteAsync(string id);
}
