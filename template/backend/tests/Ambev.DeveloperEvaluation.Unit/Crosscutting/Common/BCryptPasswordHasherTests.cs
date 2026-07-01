using Ambev.DeveloperEvaluation.Common.Security;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Crosscutting.Common
{
    public class BCryptPasswordHasherTests
    {
        private readonly BCryptPasswordHasher _hasher = new();

        [Fact]
        public void HashPassword_Should_Return_Hashed_String()
        {
            var hash = _hasher.HashPassword("TestPassword123");

            hash.Should().NotBeNullOrEmpty();
            hash.Should().NotBe("TestPassword123");
        }

        [Fact]
        public void VerifyPassword_Should_Return_True_For_Correct_Password()
        {
            var password = "TestPassword123";
            var hash = _hasher.HashPassword(password);

            _hasher.VerifyPassword(password, hash).Should().BeTrue();
        }

        [Fact]
        public void VerifyPassword_Should_Return_False_For_Wrong_Password()
        {
            var hash = _hasher.HashPassword("CorrectPassword");

            _hasher.VerifyPassword("WrongPassword", hash).Should().BeFalse();
        }
    }
}
