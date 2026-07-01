using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.Application.Commands.Products;

namespace Ambev.DeveloperEvaluation.Application.Mappers.Products
{
    public class UpdateProductMapper : Profile
    {
        public UpdateProductMapper()
        {
            CreateMap<UpdateProductCommand, Product>();
            CreateMap<Product, UpdateProductResult>();
        }
    }
}