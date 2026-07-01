using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Application.Results.Carts;

namespace Ambev.DeveloperEvaluation.Application.Mappers.Carts
{
    public class ListCartsProfile : Profile
    {
        public ListCartsProfile()
        {
            CreateMap<Cart, ListCartsResult>().ReverseMap();
        }
    }
}