using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

public class BranchRepository : BaseRepository<Branch>, IBranchRepository
{
    private readonly DbSet<Branch> _dbSet;
    private readonly DefaultContext _context;

    public BranchRepository(DefaultContext context) : base(context)
    {
        _context = context;
        _dbSet = _context.Set<Branch>();
    }    

    public async Task<Branch> GetByTitleAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Name == name);
        }
        catch (Exception ex)
        {

            throw new ValidationException(ex.Message);
        }
    }
}
