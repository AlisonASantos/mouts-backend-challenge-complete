using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Commands.Products
{
    public class ListProductsCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_ListProductsResultList()
        {
            var command = new ListProductsCommand();
            Assert.IsAssignableFrom<IRequest<List<ListProductsResult>>>(command);
        }

        [Fact]
        public void Should_Assign_Properties_Correctly()
        {
            var command = new ListProductsCommand
            {
                Title = "Test Product",
                Price = 50m,
                Description = "Test Description"
            };

            Assert.Equal("Test Product", command.Title);
            Assert.Equal(50m, command.Price);
            Assert.Equal("Test Description", command.Description);
        }

        [Fact]
        public void Should_Have_Default_Values()
        {
            var command = new ListProductsCommand();

            Assert.Null(command.Title);
            Assert.Equal(0m, command.Price);
            Assert.Null(command.Description);
        }
    }
}
