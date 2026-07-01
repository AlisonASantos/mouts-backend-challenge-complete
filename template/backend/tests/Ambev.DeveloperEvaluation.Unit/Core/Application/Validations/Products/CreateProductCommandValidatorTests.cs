using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Validations.Products;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Validations.Products
{
    public class CreateProductCommandValidatorTests
    {
        private readonly CreateProductCommandValidator _validator;

        public CreateProductCommandValidatorTests()
        {
            _validator = new CreateProductCommandValidator();
        }

        [Fact]
        public void Should_Pass_When_Valid_Command()
        {
            var command = new CreateProductCommand
            {
                Title = "Product 1",
                Description = "This is a test product",
                Price = 100
            };

            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Title_Is_Empty()
        {
            var command = new CreateProductCommand { Title = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Title);
        }

        [Fact]
        public void Should_Fail_When_Description_Is_Empty()
        {
            var command = new CreateProductCommand { Description = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Description);
        }

        [Fact]
        public void Should_Fail_When_Price_Is_Negative()
        {
            var command = new CreateProductCommand { Price = -10 };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Price);
        }
    }
}