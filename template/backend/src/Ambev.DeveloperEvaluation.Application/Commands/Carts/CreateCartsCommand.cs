using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Carts;

public class CreateCartCommand : IRequest<CreateCartResult>
{
    public required Guid CompanyId { get; set; }
    public required Guid BranchId { get; set; }
    public required Guid ProductId { get; set; }
    public required Guid UserId { get; set; }
    public required int QuantityOfProducts { get; set; }
    public DateTime CartDate { get; set; }
    public CartStatus Status { get; set; }
}