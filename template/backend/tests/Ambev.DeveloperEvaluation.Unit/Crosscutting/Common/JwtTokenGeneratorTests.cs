using Ambev.DeveloperEvaluation.Common.Security;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Crosscutting.Common
{
    public class JwtTokenGeneratorTests
    {
        [Fact]
        public void GenerateToken_Should_Return_Valid_Token()
        {
            var inMemorySettings = new Dictionary<string, string>
            {
                { "Jwt:SecretKey", "ThisIsAVeryLongSecretKeyForTestingPurposes1234567890" }
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings!)
                .Build();

            var generator = new JwtTokenGenerator(configuration);

            var user = Substitute.For<IUser>();
            user.Id.Returns(Guid.NewGuid().ToString());
            user.Username.Returns("testuser");
            user.Role.Returns("Customer");

            var token = generator.GenerateToken(user);

            token.Should().NotBeNullOrEmpty();
            token.Split('.').Should().HaveCount(3);
        }
    }
}
