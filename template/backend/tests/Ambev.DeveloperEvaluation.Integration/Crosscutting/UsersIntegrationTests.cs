using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Results.Sales;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Crosscutting;

public class SalesCrosscuttingIntegrationTests : IntegrationTestBase
{
    [Fact]
    public async Task CreateSale_Should_Persist_And_CalculateDiscounts()
    {
        var command = new CreateSaleCommand
        {
            SaleNumber = "SALE-001",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Test Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product A",
                    Quantity = 5,
                    UnitPrice = 100m
                }
            }
        };

        var result = await Mediator.Send(command);

        result.Should().NotBeNull();
        result.SaleNumber.Should().StartWith("VENDA-");
        result.Items.Should().HaveCount(1);
        result.Items[0].Discount.Should().Be(50m); // 5 items * 100 * 10%
        result.TotalAmount.Should().Be(450m); // 500 - 50
    }

    [Fact]
    public async Task CreateSale_WithInvalidData_Should_ThrowValidationException()
    {
        var command = new CreateSaleCommand
        {
            SaleNumber = "",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.Empty,
            CustomerName = "",
            BranchId = Guid.Empty,
            BranchName = "",
            Items = new List<CreateSaleItemCommand>()
        };

        await Assert.ThrowsAsync<ValidationException>(() => Mediator.Send(command));
    }
}
