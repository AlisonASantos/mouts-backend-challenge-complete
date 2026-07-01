using Ambev.DeveloperEvaluation.Application.Results.Sales;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.ListSales
{
    public class ListSalesProfile : Profile
    {
        public ListSalesProfile()
        {
            CreateMap<ListSalesResult, ListSalesResponse>();
        }
    }
}
