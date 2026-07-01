using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.Domain.Entities;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.Application.Mappers.Products
{
    public class GetProductMapper : Profile
    {
        public GetProductMapper()
        {
            CreateMap<GetProductCommand, Product>();
            CreateMap<Product, GetProductResult>();
        }
    }
}