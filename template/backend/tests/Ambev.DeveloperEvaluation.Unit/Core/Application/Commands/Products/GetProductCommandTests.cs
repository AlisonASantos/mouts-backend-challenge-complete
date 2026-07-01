using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Commands.Products
{
    public class GetProductCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_GetProductResult()
        {
            var command = new GetProductCommand(Guid.NewGuid());
            Assert.IsAssignableFrom<IRequest<GetProductResult>>(command);
        }

        [Fact]
        public void Constructor_Should_Assign_Id_Correctly()
        {
            var id = Guid.NewGuid();
            var command = new GetProductCommand(id);

            Assert.Equal(id, command.Id);
        }
    }
}
