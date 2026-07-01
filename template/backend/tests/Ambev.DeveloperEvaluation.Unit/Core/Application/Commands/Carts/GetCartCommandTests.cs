using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Commands.Carts
{
    public class GetCartCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_GetCartResult()
        {
            var command = new GetCartCommand(Guid.NewGuid());
            Assert.IsAssignableFrom<IRequest<GetCartResult>>(command);
        }

        [Fact]
        public void Constructor_Should_Assign_Id_Correctly()
        {
            var id = Guid.NewGuid();
            var command = new GetCartCommand(id);

            Assert.Equal(id, command.Id);
        }
    }
}