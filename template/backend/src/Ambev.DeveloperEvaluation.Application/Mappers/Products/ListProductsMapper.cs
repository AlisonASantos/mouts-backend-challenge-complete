using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Application.Results.Products;

namespace Ambev.DeveloperEvaluation.Application.Mappers.Products
{
    public class ListProductsMapper : Profile
    {
        public ListProductsMapper()
        {
            CreateMap<Product, ListProductsResult>().ReverseMap();
        }
    }
}