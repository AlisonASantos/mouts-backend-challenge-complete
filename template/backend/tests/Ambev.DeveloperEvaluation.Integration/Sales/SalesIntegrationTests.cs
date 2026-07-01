using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Sales;

public class SalesIntegrationTests : IntegrationTestBase
{
    [Fact]
    public async Task CreateSale_Should_PersistSaleWithItems()
    {
        var command = new CreateSaleCommand
        {
            SaleNumber = "SALE-INT-001",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Integration Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Integration Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product A",
                    Quantity = 5,
                    UnitPrice = 100m
                },
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product B",
                    Quantity = 12,
                    UnitPrice = 50m
                }
            }
        };

        var result = await Mediator.Send(command);

        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.SaleNumber.Should().Be("SALE-INT-001");
        result.TotalAmount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateSale_And_GetById_Should_ReturnSaleWithItems()
    {
        var createCommand = new CreateSaleCommand
        {
            SaleNumber = "SALE-INT-002",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Get Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Get Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product Get",
                    Quantity = 4,
                    UnitPrice = 200m
                }
            }
        };

        var createResult = await Mediator.Send(createCommand);

        var getResult = await Mediator.Send(new GetSaleCommand(createResult.Id));

        getResult.Should().NotBeNull();
        getResult.SaleNumber.Should().Be("SALE-INT-002");
        getResult.CustomerName.Should().Be("Get Customer");
        getResult.Items.Should().HaveCount(1);
        getResult.Items.First().ProductName.Should().Be("Product Get");
    }

    [Fact]
    public async Task CreateSale_And_ListSales_Should_ReturnCreatedSale()
    {
        var createCommand = new CreateSaleCommand
        {
            SaleNumber = "SALE-INT-003",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "List Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "List Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product List",
                    Quantity = 2,
                    UnitPrice = 75m
                }
            }
        };

        await Mediator.Send(createCommand);

        var listCommand = new ListSalesCommand();
        var listResult = await Mediator.Send(listCommand);

        listResult.Should().NotBeNull();
        listResult.Should().Contain(s => s.SaleNumber == "SALE-INT-003");
    }

    [Fact]
    public async Task CreateSale_And_UpdateSale_Should_ModifySale()
    {
        var createCommand = new CreateSaleCommand
        {
            SaleNumber = "SALE-INT-004",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Update Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Update Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product Original",
                    Quantity = 3,
                    UnitPrice = 100m
                }
            }
        };

        var createResult = await Mediator.Send(createCommand);

        var updateCommand = new UpdateSaleCommand
        {
            Id = createResult.Id,
            SaleNumber = "SALE-INT-004-UPDATED",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Updated Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Updated Branch",
            Items = new List<UpdateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product Updated",
                    Quantity = 6,
                    UnitPrice = 150m
                }
            }
        };

        var updateResult = await Mediator.Send(updateCommand);

        updateResult.Should().NotBeNull();
        updateResult.SaleNumber.Should().Be("SALE-INT-004-UPDATED");
        updateResult.CustomerName.Should().Be("Updated Customer");
    }

    [Fact]
    public async Task CreateSale_And_DeleteSale_Should_CancelSale()
    {
        var createCommand = new CreateSaleCommand
        {
            SaleNumber = "SALE-INT-005",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Delete Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Delete Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product Delete",
                    Quantity = 1,
                    UnitPrice = 50m
                }
            }
        };

        var createResult = await Mediator.Send(createCommand);

        var deleteCommand = new DeleteSaleCommand(createResult.Id);
        var deleteResult = await Mediator.Send(deleteCommand);

        deleteResult.Should().NotBeNull();
        deleteResult.Success.Should().BeTrue();

        var getResult = await Mediator.Send(new GetSaleCommand(createResult.Id));
        getResult.IsCancelled.Should().BeTrue();
    }

    [Fact]
    public async Task CreateSale_And_CancelItem_Should_CancelSpecificItem()
    {
        var createCommand = new CreateSaleCommand
        {
            SaleNumber = "SALE-INT-006",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "CancelItem Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "CancelItem Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product Keep",
                    Quantity = 5,
                    UnitPrice = 100m
                },
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product Cancel",
                    Quantity = 3,
                    UnitPrice = 80m
                }
            }
        };

        var createResult = await Mediator.Send(createCommand);

        var sale = await Mediator.Send(new GetSaleCommand(createResult.Id));
        var itemToCancel = sale.Items.First(i => i.ProductName == "Product Cancel");

        var cancelCommand = new CancelSaleItemCommand
        {
            SaleId = createResult.Id,
            ItemId = itemToCancel.Id
        };
        var cancelResult = await Mediator.Send(cancelCommand);

        cancelResult.Should().NotBeNull();
        cancelResult.Success.Should().BeTrue();

        var updatedSale = await Mediator.Send(new GetSaleCommand(createResult.Id));
        updatedSale.Items.First(i => i.Id == itemToCancel.Id).IsCancelled.Should().BeTrue();
        updatedSale.Items.First(i => i.ProductName == "Product Keep").IsCancelled.Should().BeFalse();
    }

    [Fact]
    public async Task CreateSale_WithDiscountTiers_Should_ApplyCorrectDiscounts()
    {
        var command = new CreateSaleCommand
        {
            SaleNumber = "SALE-INT-007",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Discount Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Discount Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "No Discount (qty 3)",
                    Quantity = 3,
                    UnitPrice = 100m
                },
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "10% Discount (qty 5)",
                    Quantity = 5,
                    UnitPrice = 100m
                },
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "20% Discount (qty 15)",
                    Quantity = 15,
                    UnitPrice = 100m
                }
            }
        };

        var result = await Mediator.Send(command);

        // 3 * 100 = 300 (no discount)
        // 5 * 100 = 500 - 10% = 450
        // 15 * 100 = 1500 - 20% = 1200
        // Total = 300 + 450 + 1200 = 1950
        result.TotalAmount.Should().Be(1950m);
    }

    [Fact]
    public async Task CreateSale_WithMoreThan20Items_Should_ThrowException()
    {
        var command = new CreateSaleCommand
        {
            SaleNumber = "SALE-INT-008",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Over Limit Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Over Limit Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Too Many",
                    Quantity = 21,
                    UnitPrice = 100m
                }
            }
        };

        var act = () => Mediator.Send(command);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Cannot sell more than 20*");
    }
}
