using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Validations.Carts;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Validations.Carts
{
    public class CreateCartCommandValidatorTests
    {
        private readonly CreateCartCommandValidator _validator;

        public CreateCartCommandValidatorTests()
        {
            _validator = new CreateCartCommandValidator();
        }

        [Fact]
        public void Should_Pass_When_Valid_Command()
        {
            var command = new CreateCartCommand
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                CartDate = DateTime.UtcNow,
                QuantityOfProducts = 5
            };

            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_CompanyId_Is_Empty()
        {
            var command = new CreateCartCommand
            {
                CompanyId = Guid.Empty,
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                QuantityOfProducts = 1
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.CompanyId);
        }

        [Fact]
        public void Should_Fail_When_BranchId_Is_Empty()
        {
            var command = new CreateCartCommand
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.Empty,
                ProductId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                QuantityOfProducts = 1
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.BranchId);
        }

        [Fact]
        public void Should_Fail_When_ProductId_Is_Empty()
        {
            var command = new CreateCartCommand
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.Empty,
                UserId = Guid.NewGuid(),
                QuantityOfProducts = 1
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.ProductId);
        }

        [Fact]
        public void Should_Fail_When_CartDate_Is_Default()
        {
            var command = new CreateCartCommand
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                QuantityOfProducts = 1,
                CartDate = default
            };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.CartDate);
        }
    }
}