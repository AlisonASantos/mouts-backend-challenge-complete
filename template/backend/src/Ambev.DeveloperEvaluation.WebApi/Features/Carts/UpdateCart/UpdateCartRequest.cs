using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart
{
    public class UpdateCartRequest
    {
        public Guid CompanyId { get; set; }
        public Guid BranchId { get; set; }
        public Guid ProductId { get; set; }
        public int QuantityOfProducts { get; set; }
        public CartStatus Status { get; set; }
    }
}
