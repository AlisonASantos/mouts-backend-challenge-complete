using Ambev.DeveloperEvaluation.Application.Commands.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.Application.Results.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Auth.AuthenticateUserFeature;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Auth.AuthenticateUserFeature
{
    public class AuthenticateUserProfileTests
    {
        private readonly IMapper _mapper;

        public AuthenticateUserProfileTests()
        {
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<AuthenticateUserProfile>();
            });
            _mapper = configuration.CreateMapper();
        }

        [Fact]
        public void Should_Map_AuthenticateUserRequest_To_AuthenticateUserCommand()
        {
            var request = new AuthenticateUserRequest
            {
                Email = "test@mail.com",
                Password = "123456"
            };

            var command = _mapper.Map<AuthenticateUserCommand>(request);

            Assert.Equal(request.Email, command.Email);
            Assert.Equal(request.Password, command.Password);
        }

        [Fact]
        public void Should_Map_AuthenticateUserResult_To_AuthenticateUserResponse()
        {
            var result = new AuthenticateUserResult
            {
                Email = "test@mail.com",
                Name = "Test User",
                Role = "Admin",
                Token = "fake-token"
            };

            var response = _mapper.Map<AuthenticateUserResponse>(result);

            Assert.Equal(result.Email, response.Email);
            Assert.Equal(result.Name, response.Name);
            Assert.Equal(result.Role, response.Role);
            Assert.Equal(result.Token, response.Token);
        }
    }
}
