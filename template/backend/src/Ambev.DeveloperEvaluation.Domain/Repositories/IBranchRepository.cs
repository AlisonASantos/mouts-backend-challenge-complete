using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Repositories;

public interface IBranchRepository : IBaseRepository<Branch>
{
    Task<Branch> GetByTitleAsync(string title, CancellationToken cancellationToken = default);

}
