using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart
{
    public class UpdateCartResponse
    {
        public Guid Id { get; set; }
        public decimal TotalAmount { get; set; }
        public int QuantityOfProducts { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountTotalValue { get; set; }
        public decimal OriginalTotalValue { get; set; }
        public CartStatus Status { get; set; }
    }
}
