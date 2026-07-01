using Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Carts.GetCart
{
    public class GetCartRequestValidatorTests
    {
        private readonly GetCartRequestValidator _validator;

        public GetCartRequestValidatorTests()
        {
            _validator = new GetCartRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Id_Is_Empty()
        {
            var request = new GetCartRequest { Id = Guid.Empty };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Id);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Id_Is_Valid()
        {
            var request = new GetCartRequest { Id = Guid.NewGuid() };

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveValidationErrorFor(x => x.Id);
        }
    }
}