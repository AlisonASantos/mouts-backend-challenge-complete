using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Repositories;

public interface ICompanyRepository : IBaseRepository<Company>
{
    Task<Company> GetByTitleAsync(string title, CancellationToken cancellationToken = default);

}
