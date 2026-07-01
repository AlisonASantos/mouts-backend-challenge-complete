using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Validations.Carts;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Validations.Carts
{
    public class GetCartValidatorTests
    {
        private readonly GetCartValidator _validator;

        public GetCartValidatorTests()
        {
            _validator = new GetCartValidator();
        }

        [Fact]
        public void Should_Pass_When_Id_Is_Valid()
        {
            var command = new GetCartCommand(Guid.NewGuid());
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Id_Is_Empty()
        {
            var command = new GetCartCommand(Guid.Empty);
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Id);
        }
    }
}