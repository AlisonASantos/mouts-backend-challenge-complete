using Xunit;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using MediatR;

namespace Tests.Core.Application.Commands.Users
{
    public class GetUserCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_GetUserResult()
        {
            var command = new GetUserCommand(Guid.NewGuid());
            Assert.IsAssignableFrom<IRequest<GetUserResult>>(command);
        }

        [Fact]
        public void Constructor_Should_Assign_Id_Correctly()
        {
            var guid = Guid.NewGuid();
            var command = new GetUserCommand(guid);

            Assert.Equal(guid, command.Id);
        }
    }
}
