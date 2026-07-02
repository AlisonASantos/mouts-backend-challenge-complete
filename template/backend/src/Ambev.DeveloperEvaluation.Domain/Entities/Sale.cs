using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Domain.Entities
{
    public class Sale : BaseEntity
    {
        public int SaleSequence { get; set; }
        public string SaleNumber { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public Guid BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public bool IsCancelled { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<SaleItem> Items { get; set; } = new List<SaleItem>();

        public void CalculateTotalAmount()
        {
            TotalAmount = Items.Where(i => !i.IsCancelled).Sum(i => i.TotalAmount);
        }

        public void Cancel()
        {
            IsCancelled = true;
            UpdatedAt = DateTime.UtcNow;
            foreach (var item in Items)
                item.Cancel();
        }

        public void CancelItem(Guid itemId)
        {
            var item = Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                throw new KeyNotFoundException($"Item with ID {itemId} not found in sale {Id}");

            item.Cancel();
            CalculateTotalAmount();
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
