using Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Products.CreateProduct
{
    public class CreateProductRequestValidatorTests
    {
        private readonly CreateProductRequestValidator _validator;

        public CreateProductRequestValidatorTests()
        {
            _validator = new CreateProductRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Title_Is_Empty()
        {
            var request = new CreateProductRequest { Title = "", Description = "Valid", Price = 10 };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Title);
        }

        [Fact]
        public void Should_Have_Error_When_Description_Is_Empty()
        {
            var request = new CreateProductRequest { Title = "Valid", Description = "", Price = 10 };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Description);
        }

        [Fact]
        public void Should_Have_Error_When_Price_Is_Negative()
        {
            var request = new CreateProductRequest { Title = "Valid", Description = "Valid", Price = -1 };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Price);
        }

        [Fact]
        public void Should_Not_Have_Error_For_Valid_Request()
        {
            var request = new CreateProductRequest { Title = "Valid", Description = "Valid", Price = 10 };
            var result = _validator.TestValidate(request);
            result.ShouldNotHaveValidationErrorFor(r => r.Title);
            result.ShouldNotHaveValidationErrorFor(r => r.Description);
            result.ShouldNotHaveValidationErrorFor(r => r.Price);
        }
    }
}