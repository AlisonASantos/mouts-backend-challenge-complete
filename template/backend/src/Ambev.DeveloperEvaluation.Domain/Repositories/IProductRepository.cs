using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Repositories;

public interface IProductRepository : IBaseRepository<Product>
{
    Task<Product> GetByTitleAsync(string title, CancellationToken cancellationToken = default);

}
