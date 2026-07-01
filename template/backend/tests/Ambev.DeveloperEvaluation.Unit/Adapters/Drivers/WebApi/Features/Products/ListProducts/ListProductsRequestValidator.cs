using Ambev.DeveloperEvaluation.WebApi.Features.Products.ListProducts;
using FluentValidation;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Products.ListProducts
{
    public class ListProductsRequestValidator : AbstractValidator<ListProductsRequest>
    {
        public ListProductsRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Product ID is required");
        }
    }

    public class ListProductsRequestValidatorTests
    {
        private readonly ListProductsRequestValidator _validator;

        public ListProductsRequestValidatorTests()
        {
            _validator = new ListProductsRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Id_Is_Empty()
        {
            var request = new ListProductsRequest { Id = Guid.Empty };
            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(r => r.Id);
        }

        [Fact]
        public void Should_Not_Have_Error_For_Valid_Id()
        {
            var request = new ListProductsRequest { Id = Guid.NewGuid() };
            var result = _validator.TestValidate(request);

            result.ShouldNotHaveValidationErrorFor(r => r.Id);
        }
    }
}
