using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Specifications;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Specifications
{
    public class ActiveUserSpecificationTests
    {
        [Fact]
        public void IsSatisfiedBy_Should_Return_True_When_Active()
        {
            var spec = new ActiveUserSpecification();
            var user = new User { Status = UserStatus.Active };

            spec.IsSatisfiedBy(user).Should().BeTrue();
        }

        [Fact]
        public void IsSatisfiedBy_Should_Return_False_When_Inactive()
        {
            var spec = new ActiveUserSpecification();
            var user = new User { Status = UserStatus.Inactive };

            spec.IsSatisfiedBy(user).Should().BeFalse();
        }

        [Fact]
        public void IsSatisfiedBy_Should_Return_False_When_Suspended()
        {
            var spec = new ActiveUserSpecification();
            var user = new User { Status = UserStatus.Suspended };

            spec.IsSatisfiedBy(user).Should().BeFalse();
        }
    }
}
