using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Results.Sales;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.UseCases.Sales;

public class ListSalesHandler : IRequestHandler<ListSalesCommand, List<ListSalesResult>>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;

    public ListSalesHandler(ISaleRepository saleRepository, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
    }

    public async Task<List<ListSalesResult>> Handle(ListSalesCommand command, CancellationToken cancellationToken)
    {
        var sales = await _saleRepository.ListWithItemsAsync(cancellationToken);
        return _mapper.Map<List<ListSalesResult>>(sales);
    }
}
