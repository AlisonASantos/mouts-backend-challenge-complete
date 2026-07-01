using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Carts.CreateCart
{
    public class CreateCartRequestValidatorTests
    {
        private readonly CreateCartRequestValidator _validator;

        public CreateCartRequestValidatorTests()
        {
            _validator = new CreateCartRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_CompanyId_Is_Empty()
        {
            var request = new CreateCartRequest
            {
                CompanyId = Guid.Empty,
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 1,
                Status = CartStatus.Created
            };

            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(x => x.CompanyId);
        }

        [Fact]
        public void Should_Have_Error_When_Status_Is_Unknown()
        {
            var request = new CreateCartRequest
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 1,
                Status = CartStatus.Unknown
            };

            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(x => x.Status);
        }

        [Fact]
        public void Should_Not_Have_Errors_For_Valid_Request()
        {
            var request = new CreateCartRequest
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 2,
                Status = CartStatus.Created
            };

            var result = _validator.TestValidate(request);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}