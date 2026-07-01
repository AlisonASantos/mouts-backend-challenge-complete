using Ambev.DeveloperEvaluation.WebApi.Features.Users.ListUsers;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Users.ListUsers
{
    public class ListUsersRequestValidatorTests
    {
        private readonly ListUsersRequestValidator _validator;

        public ListUsersRequestValidatorTests()
        {
            _validator = new ListUsersRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Id_Is_Empty()
        {
            var request = new ListUsersRequest { Id = Guid.Empty };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Id);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Id_Is_Valid()
        {
            var request = new ListUsersRequest { Id = Guid.NewGuid() };

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveValidationErrorFor(x => x.Id);
        }
    }
}