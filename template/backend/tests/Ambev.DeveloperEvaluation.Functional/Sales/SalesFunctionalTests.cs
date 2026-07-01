using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Functional.Sales;

/// <summary>
/// Functional tests simulating complete business flows for Sales.
/// Tests the entire lifecycle: create -> query -> update -> cancel.
/// </summary>
public class SalesFunctionalTests : FunctionalTestBase
{
    [Fact]
    public async Task SaleLifecycle_CreateQueryUpdateCancel_Should_WorkEndToEnd()
    {
        // 1. Create a sale
        var createCommand = new CreateSaleCommand
        {
            SaleNumber = "SALE-FUNC-001",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Functional Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Functional Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Functional Product",
                    Quantity = 5,
                    UnitPrice = 200m
                }
            }
        };

        var createResult = await Mediator.Send(createCommand);
        createResult.Should().NotBeNull();
        createResult.SaleNumber.Should().Be("SALE-FUNC-001");
        // 5 * 200 = 1000 - 10% = 900
        createResult.TotalAmount.Should().Be(900m);

        // 2. Query the sale
        var getResult = await Mediator.Send(new GetSaleCommand(createResult.Id));
        getResult.Should().NotBeNull();
        getResult.SaleNumber.Should().Be("SALE-FUNC-001");
        getResult.Items.Should().HaveCount(1);
        getResult.IsCancelled.Should().BeFalse();

        // 3. Update the sale
        var updateCommand = new UpdateSaleCommand
        {
            Id = createResult.Id,
            SaleNumber = "SALE-FUNC-001-V2",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Updated Functional Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Updated Branch",
            Items = new List<UpdateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Updated Product",
                    Quantity = 10,
                    UnitPrice = 100m
                }
            }
        };

        var updateResult = await Mediator.Send(updateCommand);
        updateResult.Should().NotBeNull();
        updateResult.SaleNumber.Should().Be("SALE-FUNC-001-V2");
        // 10 * 100 = 1000 - 20% = 800
        updateResult.TotalAmount.Should().Be(800m);

        // 4. Cancel the sale
        var deleteResult = await Mediator.Send(new DeleteSaleCommand(createResult.Id));
        deleteResult.Success.Should().BeTrue();

        // 5. Verify it's cancelled
        var cancelledSale = await Mediator.Send(new GetSaleCommand(createResult.Id));
        cancelledSale.IsCancelled.Should().BeTrue();
    }

    [Fact]
    public async Task SaleWithMultipleItems_DiscountTiers_Should_ApplyCorrectly()
    {
        var createCommand = new CreateSaleCommand
        {
            SaleNumber = "SALE-FUNC-002",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Discount Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Discount Test Branch",
            Items = new List<CreateSaleItemCommand>
            {
                // No discount: 2 * 50 = 100
                new() { ProductId = Guid.NewGuid(), ProductName = "Item A", Quantity = 2, UnitPrice = 50m },
                // 10% discount: 6 * 80 = 480 - 48 = 432
                new() { ProductId = Guid.NewGuid(), ProductName = "Item B", Quantity = 6, UnitPrice = 80m },
                // 20% discount: 15 * 40 = 600 - 120 = 480
                new() { ProductId = Guid.NewGuid(), ProductName = "Item C", Quantity = 15, UnitPrice = 40m }
            }
        };

        var result = await Mediator.Send(createCommand);

        result.TotalAmount.Should().Be(100m + 432m + 480m); // 1012

        var sale = await Mediator.Send(new GetSaleCommand(result.Id));
        sale.Items.Should().HaveCount(3);
    }

    [Fact]
    public async Task CancelItem_Should_RecalculateTotalAndKeepOtherItems()
    {
        var createCommand = new CreateSaleCommand
        {
            SaleNumber = "SALE-FUNC-003",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Cancel Item Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Cancel Item Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "Keep This", Quantity = 4, UnitPrice = 100m },
                new() { ProductId = Guid.NewGuid(), ProductName = "Cancel This", Quantity = 4, UnitPrice = 100m }
            }
        };

        var createResult = await Mediator.Send(createCommand);
        // Each item: 4 * 100 = 400 - 10% = 360. Total = 720
        createResult.TotalAmount.Should().Be(720m);

        var sale = await Mediator.Send(new GetSaleCommand(createResult.Id));
        var itemToCancel = sale.Items.First(i => i.ProductName == "Cancel This");

        var cancelResult = await Mediator.Send(new CancelSaleItemCommand
        {
            SaleId = createResult.Id,
            ItemId = itemToCancel.Id
        });
        cancelResult.Success.Should().BeTrue();

        var updatedSale = await Mediator.Send(new GetSaleCommand(createResult.Id));
        updatedSale.TotalAmount.Should().Be(360m); // Only the "Keep This" item remains active
        updatedSale.Items.First(i => i.ProductName == "Cancel This").IsCancelled.Should().BeTrue();
        updatedSale.Items.First(i => i.ProductName == "Keep This").IsCancelled.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateCancelledSale_Should_ThrowException()
    {
        var createCommand = new CreateSaleCommand
        {
            SaleNumber = "SALE-FUNC-004",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Cancelled Update Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Cancelled Update Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "Product", Quantity = 1, UnitPrice = 50m }
            }
        };

        var createResult = await Mediator.Send(createCommand);
        await Mediator.Send(new DeleteSaleCommand(createResult.Id));

        var updateCommand = new UpdateSaleCommand
        {
            Id = createResult.Id,
            SaleNumber = "SHOULD-FAIL",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Should Fail",
            BranchId = Guid.NewGuid(),
            BranchName = "Should Fail",
            Items = new List<UpdateSaleItemCommand>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "Fail", Quantity = 1, UnitPrice = 50m }
            }
        };

        var act = () => Mediator.Send(updateCommand);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Cannot update a cancelled sale*");
    }

    [Fact]
    public async Task BusinessRule_MaxQuantity20_Should_BeEnforced()
    {
        var command = new CreateSaleCommand
        {
            SaleNumber = "SALE-FUNC-005",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Max Qty Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Max Qty Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "Over 20", Quantity = 21, UnitPrice = 10m }
            }
        };

        var act = () => Mediator.Send(command);
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task BusinessRule_NoDiscountBelow4_Should_BeEnforced()
    {
        var command = new CreateSaleCommand
        {
            SaleNumber = "SALE-FUNC-006",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "No Discount Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "No Discount Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "3 Items No Discount", Quantity = 3, UnitPrice = 100m }
            }
        };

        var result = await Mediator.Send(command);
        // 3 * 100 = 300 (no discount applied)
        result.TotalAmount.Should().Be(300m);
    }
}
