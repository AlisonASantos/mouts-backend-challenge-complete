using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Commands.Products
{
    public class UpdateProductCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_UpdateProductResult()
        {
            var command = new UpdateProductCommand();
            Assert.IsAssignableFrom<IRequest<UpdateProductResult>>(command);
        }

        [Fact]
        public void Should_Assign_Properties_Correctly()
        {
            var command = new UpdateProductCommand
            {
                Title = "Updated Product",
                Price = 200m,
                Description = "Updated Description"
            };

            Assert.Equal("Updated Product", command.Title);
            Assert.Equal(200m, command.Price);
            Assert.Equal("Updated Description", command.Description);
        }

        [Fact]
        public void Should_Have_Default_Values()
        {
            var command = new UpdateProductCommand();

            Assert.Null(command.Title);
            Assert.Equal(0m, command.Price);
            Assert.Null(command.Description);
        }
    }
}
