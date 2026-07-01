using Ambev.DeveloperEvaluation.Application.Results.Sales;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Sales;

public class CancelSaleItemCommand : IRequest<CancelSaleItemResult>
{
    public Guid SaleId { get; set; }
    public Guid ItemId { get; set; }
}
