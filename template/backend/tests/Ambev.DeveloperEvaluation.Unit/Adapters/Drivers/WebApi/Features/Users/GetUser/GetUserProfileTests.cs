using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.GetUser;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Users.GetUser
{
    public class GetUserProfileTests
    {
        private readonly IMapper _mapper;

        public GetUserProfileTests()
        {
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<GetUserProfile>();
            });

            configuration.AssertConfigurationIsValid();
            _mapper = configuration.CreateMapper();
        }

        [Fact]
        public void Should_Map_GetUserRequest_To_GetUserCommand()
        {
            var request = new GetUserRequest
            {
                Id = Guid.NewGuid()
            };

            var command = _mapper.Map<GetUserCommand>(request);

            Assert.Equal(request.Id, command.Id);
        }

        [Fact]
        public void Should_Map_GetUserResult_To_GetUserResponse()
        {
            var result = new GetUserResult
            {
                Id = Guid.NewGuid(),
                Username = "user1",
                Email = "user1@mail.com",
                Phone = "+123456789",
                Role = Ambev.DeveloperEvaluation.Domain.Enums.UserRole.Admin,
                Status = Ambev.DeveloperEvaluation.Domain.Enums.UserStatus.Active
            };

            var response = _mapper.Map<GetUserResponse>(result);

            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.Username, response.Username);
            Assert.Equal(result.Email, response.Email);
            Assert.Equal(result.Phone, response.Phone);
            Assert.Equal(result.Role, response.Role);
            Assert.Equal(result.Status, response.Status);
        }
    }
}