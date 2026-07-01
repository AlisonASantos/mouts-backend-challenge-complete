using Ambev.DeveloperEvaluation.WebApi.Features.Users.GetUser;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Users.GetUser
{
    public class GetUserRequestValidatorTests
    {
        private readonly GetUserRequestValidator _validator;

        public GetUserRequestValidatorTests()
        {
            _validator = new GetUserRequestValidator();
        }

        [Fact]
        public void Should_Not_Have_Error_For_Valid_Request()
        {
            var request = new GetUserRequest
            {
                Id = Guid.NewGuid()
            };

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Have_Error_When_Id_Is_Empty()
        {
            var request = new GetUserRequest
            {
                Id = Guid.Empty
            };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Id)
                  .WithErrorMessage("User ID is required");
        }
    }
}