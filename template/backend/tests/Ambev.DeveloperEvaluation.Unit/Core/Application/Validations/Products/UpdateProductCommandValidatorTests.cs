using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Validations.Products;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Validations.Products
{
    public class UpdateProductCommandValidatorTests
    {
        private readonly UpdateProductCommandValidator _validator;

        public UpdateProductCommandValidatorTests()
        {
            _validator = new UpdateProductCommandValidator();
        }

        [Fact]
        public void Should_Pass_When_Valid_Command()
        {
            var command = new UpdateProductCommand
            {
                Title = "Updated Product",
                Description = "Updated description",
                Price = 200
            };

            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Title_Is_Empty()
        {
            var command = new UpdateProductCommand { Title = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Title);
        }

        [Fact]
        public void Should_Fail_When_Description_Is_Empty()
        {
            var command = new UpdateProductCommand { Description = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Description);
        }

        [Fact]
        public void Should_Fail_When_Price_Is_Negative()
        {
            var command = new UpdateProductCommand { Price = -1 };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Price);
        }
    }
}