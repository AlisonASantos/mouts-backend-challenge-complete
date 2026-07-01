using Ambev.DeveloperEvaluation.Domain.Entities;
using System.Threading.Tasks;

namespace Ambev.DeveloperEvaluation.Domain.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User> GetByUserNameAsync(string username, CancellationToken cancellationToken = default);
}
