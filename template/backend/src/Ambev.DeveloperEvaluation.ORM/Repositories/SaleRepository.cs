using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories
{
    public class SaleRepository : BaseRepository<Sale>, ISaleRepository
    {
        private readonly DefaultContext _context;

        public SaleRepository(DefaultContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Sale?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Sales
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public async Task<List<Sale>> ListWithItemsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Sales
                .Include(s => s.Items)
                .ToListAsync(cancellationToken);
        }

        public async Task<int> GetNextSaleNumberAsync(CancellationToken cancellationToken = default)
        {
            var maxNumber = await _context.Sales
                .MaxAsync(s => (int?)s.SaleSequence, cancellationToken) ?? 0;
            return maxNumber + 1;
        }
    }
}
