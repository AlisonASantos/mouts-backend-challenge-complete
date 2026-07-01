using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Application.Results.Carts;

namespace Ambev.DeveloperEvaluation.Application.Mappers.Carts;

public class GetCartMapper : Profile
{
    public GetCartMapper()
    {
        CreateMap<Cart, GetCartResult>();
    }
}
