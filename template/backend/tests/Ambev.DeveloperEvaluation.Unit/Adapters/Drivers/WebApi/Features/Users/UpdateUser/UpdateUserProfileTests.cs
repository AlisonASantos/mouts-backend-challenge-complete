using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.UpdateUser;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Users.UpdateUser
{
    public class UpdateUserProfileTests
    {
        private readonly IMapper _mapper;

        public UpdateUserProfileTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<UpdateUserProfile>();
            });
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Should_Map_UpdateUserRequest_To_UpdateUserCommand()
        {
            var request = new UpdateUserRequest
            {
                Username = "username",
                Email = "test@mail.com",
                Phone = "+5511999999999",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            var command = _mapper.Map<UpdateUserCommand>(request);

            Assert.Equal(request.Username, command.Username);
            Assert.Equal(request.Email, command.Email);
            Assert.Equal(request.Phone, command.Phone);
            Assert.Equal(request.Status, command.Status);
            Assert.Equal(request.Role, command.Role);
        }

        [Fact]
        public void Should_Map_UpdateUserResult_To_UpdateUserResponse()
        {
            var result = new UpdateUserResult
            {
                Id = Guid.NewGuid(),
                Username = "username",
                Email = "test@mail.com",
                Phone = "+5511999999999",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            var response = _mapper.Map<UpdateUserResponse>(result);

            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.Username, response.Username);
            Assert.Equal(result.Email, response.Email);
            Assert.Equal(result.Phone, response.Phone);
            Assert.Equal(result.Status, response.Status);
            Assert.Equal(result.Role, response.Role);
        }
    }
}