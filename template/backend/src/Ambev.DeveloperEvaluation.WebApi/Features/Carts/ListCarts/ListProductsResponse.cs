using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.ListCarts
{
    public class ListCartsResponse
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ProductId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid BranchId { get; set; }
        public DateTime CartDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int QuantityOfProducts { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountTotalValue { get; set; }
        public decimal OriginalTotalValue { get; set; }
        public CartStatus Status { get; set; }
    }
}
