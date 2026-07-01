using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    private readonly DbSet<User> _dbSet;
    private readonly DefaultContext _context;

    public UserRepository(DefaultContext context) : base(context)
    {
        _context = context;
        _dbSet = _context.Set<User>();
    }   

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
        catch (Exception ex)
        {

            throw new ValidationException(ex.Message);
        }
    }

    public async Task<User> GetByUserNameAsync(string username, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
        }
        catch (Exception ex)
        {

            throw new ValidationException(ex.Message);
        }
    }
}
