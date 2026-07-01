using Ambev.DeveloperEvaluation.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ambev.DeveloperEvaluation.Domain.Entities
{
    public class Cart : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid ProductId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid BranchId { get; set; }
        public DateTime CartDate { get; set; }
        public decimal TotalAmount { get; set; }
        public required int QuantityOfProducts { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountTotalValue { get; set; }
        public decimal OriginalTotalValue { get; set; }

        [NotMapped]
        public User? User { get; set; }
        [NotMapped]
        public required Product Product { get; set; }
        [NotMapped]
        public Branch? Branch { get; set; }

        public CartStatus Status { get; set; }
    }
}
