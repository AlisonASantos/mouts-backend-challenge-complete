using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Validations.Products;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Validations.Products
{
    public class GetProductValidatorTests
    {
        private readonly GetProductValidator _validator;

        public GetProductValidatorTests()
        {
            _validator = new GetProductValidator();
        }

        [Fact]
        public void Should_Pass_When_Id_Is_Valid()
        {
            var command = new GetProductCommand(Guid.NewGuid());
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Id_Is_Empty()
        {
            var command = new GetProductCommand(Guid.Empty);
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Id);
        }
    }
}