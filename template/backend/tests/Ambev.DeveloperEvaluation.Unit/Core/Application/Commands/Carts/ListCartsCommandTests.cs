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
    }
}
