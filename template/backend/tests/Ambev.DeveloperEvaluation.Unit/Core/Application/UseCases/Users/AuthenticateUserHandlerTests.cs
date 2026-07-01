using Ambev.DeveloperEvaluation.Application.Commands.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.Application.UseCases.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Users
{
    public class AuthenticateUserHandlerTests
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly AuthenticateUserHandler _handler;

        public AuthenticateUserHandlerTests()
        {
            _userRepository = Substitute.For<IUserRepository>();
            _passwordHasher = Substitute.For<IPasswordHasher>();
            _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
            _handler = new AuthenticateUserHandler(_userRepository, _passwordHasher, _jwtTokenGenerator);
        }

        [Fact]
        public async Task Handle_Should_Return_Token_When_Credentials_Are_Valid()
        {
            var command = new AuthenticateUserCommand { Email = "test@test.com", Password = "P@ss123" };
            var user = new User
            {
                Username = "testuser",
                Email = "test@test.com",
                Password = "hashedpassword",
                Role = UserRole.Customer,
                Status = UserStatus.Active,
                Phone = "+5511999888777"
            };

            _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns(user);
            _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(true);
            _jwtTokenGenerator.GenerateToken(Arg.Any<IUser>()).Returns("jwt-token-123");

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeNull();
            result.Token.Should().Be("jwt-token-123");
            result.Email.Should().Be("test@test.com");
            result.Name.Should().Be("testuser");
        }

        [Fact]
        public async Task Handle_Should_Throw_When_User_Not_Found()
        {
            var command = new AuthenticateUserCommand { Email = "notfound@test.com", Password = "P@ss123" };
            _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns((User?)null);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_Throw_When_Password_Wrong()
        {
            var command = new AuthenticateUserCommand { Email = "test@test.com", Password = "wrong" };
            var user = new User
            {
                Username = "testuser",
                Email = "test@test.com",
                Password = "hashedpassword",
                Role = UserRole.Customer,
                Status = UserStatus.Active,
                Phone = "+5511999888777"
            };

            _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns(user);
            _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(false);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}
