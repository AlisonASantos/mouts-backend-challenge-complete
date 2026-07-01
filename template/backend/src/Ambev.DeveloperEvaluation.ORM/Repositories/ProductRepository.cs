using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    private readonly DbSet<Product> _dbSet;
    private readonly DefaultContext _context;

    public ProductRepository(DefaultContext context) : base(context)
    {
        _context = context;
        _dbSet = _context.Set<Product>();
    }
   
    public async Task<Product> GetByTitleAsync(string title, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Title == title);
        }
        catch (Exception ex)
        {

            throw new ValidationException(ex.Message);
        }
    }
}
