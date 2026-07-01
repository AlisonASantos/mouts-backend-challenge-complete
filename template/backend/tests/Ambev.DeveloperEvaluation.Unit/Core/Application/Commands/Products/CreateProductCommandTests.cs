using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Commands.Products
{
    public class CreateProductCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_CreateProductResult()
        {
            var command = new CreateProductCommand();
            Assert.IsAssignableFrom<IRequest<CreateProductResult>>(command);
        }

        [Fact]
        public void Should_Assign_Properties_Correctly()
        {
            var command = new CreateProductCommand
            {
                Title = "Product 1",
                Price = 100m,
                Description = "Sample Description"
            };

            Assert.Equal("Product 1", command.Title);
            Assert.Equal(100m, command.Price);
            Assert.Equal("Sample Description", command.Description);
        }

        [Fact]
        public void Should_Have_Default_Values()
        {
            var command = new CreateProductCommand();

            Assert.Null(command.Title);
            Assert.Equal(0m, command.Price);
            Assert.Null(command.Description);
        }
    }  
}