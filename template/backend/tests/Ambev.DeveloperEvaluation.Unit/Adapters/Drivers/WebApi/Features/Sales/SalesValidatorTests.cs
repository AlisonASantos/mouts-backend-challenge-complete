using Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Sales
{
    public class SalesValidatorTests
    {
        [Fact]
        public async Task CreateSaleRequestValidator_Should_Pass_When_Valid()
        {
            var validator = new CreateSaleRequestValidator();
            var request = new CreateSaleRequest
            {
                SaleNumber = "S1",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "C",
                BranchId = Guid.NewGuid(),
                BranchName = "B",
                Items = new List<CreateSaleItemRequest>
                {
                    new() { ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 1, UnitPrice = 10 }
                }
            };

            var result = await validator.ValidateAsync(request);
            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public async Task CreateSaleRequestValidator_Should_Fail_When_Empty()
        {
            var validator = new CreateSaleRequestValidator();
            var request = new CreateSaleRequest();

            var result = await validator.ValidateAsync(request);
            result.IsValid.Should().BeFalse();
            result.Errors.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetSaleRequestValidator_Should_Pass_When_Valid()
        {
            var validator = new GetSaleRequestValidator();
            var request = new GetSaleRequest { Id = Guid.NewGuid() };

            var result = await validator.ValidateAsync(request);
            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public async Task GetSaleRequestValidator_Should_Fail_When_Empty()
        {
            var validator = new GetSaleRequestValidator();
            var request = new GetSaleRequest { Id = Guid.Empty };

            var result = await validator.ValidateAsync(request);
            result.IsValid.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateSaleRequestValidator_Should_Pass_When_Valid()
        {
            var validator = new UpdateSaleRequestValidator();
            var request = new UpdateSaleRequest
            {
                SaleNumber = "S1",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "C",
                BranchId = Guid.NewGuid(),
                BranchName = "B",
                Items = new List<UpdateSaleItemRequest>
                {
                    new() { ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 1, UnitPrice = 10 }
                }
            };

            var result = await validator.ValidateAsync(request);
            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateSaleRequestValidator_Should_Fail_When_Empty()
        {
            var validator = new UpdateSaleRequestValidator();
            var request = new UpdateSaleRequest();

            var result = await validator.ValidateAsync(request);
            result.IsValid.Should().BeFalse();
        }
    }
}
