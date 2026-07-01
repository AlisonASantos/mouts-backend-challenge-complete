using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

public class CompanyRepository : BaseRepository<Company>, ICompanyRepository
{
    private readonly DbSet<Company> _dbSet;
    private readonly DefaultContext _context;

    public CompanyRepository(DefaultContext context) : base(context)
    {
        _context = context;
        _dbSet = _context.Set<Company>();
    }

    public async Task<Company> GetByTitleAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Name == name, cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {

            throw new ValidationException(ex.Message);
        }
    }
}
