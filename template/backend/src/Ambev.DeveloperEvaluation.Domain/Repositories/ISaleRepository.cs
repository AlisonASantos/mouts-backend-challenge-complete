using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Repositories;

public interface ISaleRepository : IBaseRepository<Sale>
{
    Task<Sale?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Sale>> ListWithItemsAsync(CancellationToken cancellationToken = default);
    Task<int> GetNextSaleNumberAsync(CancellationToken cancellationToken = default);
}
