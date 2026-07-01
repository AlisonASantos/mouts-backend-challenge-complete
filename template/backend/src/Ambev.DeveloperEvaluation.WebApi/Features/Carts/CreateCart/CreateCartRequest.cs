using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;

public class CreateCartRequest
{
    public required Guid CompanyId { get; set; }
    public required Guid BranchId { get; set; }
    public required Guid ProductId { get; set; }
    public required int QuantityOfProducts { get; set; }
    public CartStatus Status { get; set; }
}