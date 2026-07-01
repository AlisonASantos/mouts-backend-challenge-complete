using Ambev.DeveloperEvaluation.Application.Results.Sales;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Sales;

public class ListSalesCommand : IRequest<List<ListSalesResult>>
{
}
