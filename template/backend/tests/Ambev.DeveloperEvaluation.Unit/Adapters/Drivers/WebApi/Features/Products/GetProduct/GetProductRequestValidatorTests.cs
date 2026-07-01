using Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Products.GetProduct
{
    public class GetProductRequestValidatorTests
    {
        private readonly GetProductRequestValidator _validator;

        public GetProductRequestValidatorTests()
        {
            _validator = new GetProductRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Id_Is_Empty()
        {
            var request = new GetProductRequest { Id = Guid.Empty };
            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(r => r.Id);
        }

        [Fact]
        public void Should_Not_Have_Error_For_Valid_Id()
        {
            var request = new GetProductRequest { Id = Guid.NewGuid() };
            var result = _validator.TestValidate(request);

            result.ShouldNotHaveValidationErrorFor(r => r.Id);
        }
    }
}