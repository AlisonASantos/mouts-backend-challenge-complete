using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;

public class CreateCartResponse
{
    public Guid Id { get; set; }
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
    public required User User { get; set; }
    public required Product Product { get; set; }
    public required Branch Branch { get; set; }
    public CartStatus Status { get; set; }
}
