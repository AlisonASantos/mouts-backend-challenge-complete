using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Commands.Carts
{
    public class ListCartsCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_ListCartsResultList()
        {
            var command = new ListCartsCommand();
            Assert.IsAssignableFrom<IRequest<List<ListCartsResult>>>(command);
        }

        [Fact]
        public void Should_Assign_Properties_Correctly()
        {
            var command = new ListCartsCommand
            {
                Title = "Cart Product",
                Price = 150m,
                Description = "Test Description"
            };

            Assert.Equal("Cart Product", command.Title);
            Assert.Equal(150m, command.Price);
            Assert.Equal("Test Description", command.Description);
        }

        [Fact]
        public void Should_Have_Default_Values()
        {
            var command = new ListCartsCommand();

            Assert.Null(command.Title);
            Assert.Equal(0m, command.Price);
            Assert.Null(command.Description);
        }
    }
}