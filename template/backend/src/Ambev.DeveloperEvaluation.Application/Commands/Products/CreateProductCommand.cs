using Ambev.DeveloperEvaluation.Application.Results.Products;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Products
{
    public class CreateProductCommand : IRequest<CreateProductResult>
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}