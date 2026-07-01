using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Users.CreateUser
{
    public class CreateUserProfileTests
    {
        private readonly IMapper _mapper;

        public CreateUserProfileTests()
        {
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CreateUserProfile>();
            });

            configuration.AssertConfigurationIsValid();
            _mapper = configuration.CreateMapper();
        }

        [Fact]
        public void Should_Map_CreateUserRequest_To_CreateUserCommand()
        {
            var request = new CreateUserRequest
            {
                Username = "user1",
                Password = "Password123!",
                Email = "user1@mail.com",
                Phone = "+1234567890",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            var command = _mapper.Map<CreateUserCommand>(request);

            Assert.Equal(request.Username, command.Username);
            Assert.Equal(request.Password, command.Password);
            Assert.Equal(request.Email, command.Email);
            Assert.Equal(request.Phone, command.Phone);
            Assert.Equal(request.Status, command.Status);
            Assert.Equal(request.Role, command.Role);
        }

        [Fact]
        public void Should_Map_CreateUserResult_To_CreateUserResponse()
        {
            var result = new CreateUserResult
            {
                Id = Guid.NewGuid(),
                Username = "user1",
                Email = "user1@mail.com",
                Phone = "+1234567890",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            var response = _mapper.Map<CreateUserResponse>(result);

            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.Username, response.Username);
            Assert.Equal(result.Email, response.Email);
            Assert.Equal(result.Phone, response.Phone);
            Assert.Equal(result.Status, response.Status);
            Assert.Equal(result.Role, response.Role);
        }
    }
}