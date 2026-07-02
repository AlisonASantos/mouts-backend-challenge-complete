using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Sales;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Functional.BusinessFlows;

public class SalesBusinessFlowTests : FunctionalTestBase
{
    [Fact]
    public async Task Create_Sale_And_Cancel_Item_Should_Work_As_BusinessFlow()
    {
        var createSaleCommand = new CreateSaleCommand
        {
            SaleNumber = "FLOW-001",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Flow Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Flow Branch",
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
                    Quantity = 10,
                    UnitPrice = 50m
                }
            }
        };

        var createResult = await Mediator.Send(createSaleCommand);

        createResult.Should().NotBeNull();
        createResult.Items.Should().HaveCount(2);
        createResult.Items[0].Discount.Should().Be(50m); // 5 * 100 * 10%
        createResult.Items[1].Discount.Should().Be(100m); // 10 * 50 * 20%

        var getSaleCommand = new GetSaleCommand(createResult.Id);
        var getResult = await Mediator.Send(getSaleCommand);

        getResult.Should().NotBeNull();
        getResult.SaleNumber.Should().StartWith("VENDA-");
        getResult.Items.Should().HaveCount(2);

        var cancelItemCommand = new CancelSaleItemCommand
        {
            SaleId = createResult.Id,
            ItemId = createResult.Items[0].Id
        };

        var cancelResult = await Mediator.Send(cancelItemCommand);
        cancelResult.Should().NotBeNull();

        var updatedSale = await Mediator.Send(new GetSaleCommand(createResult.Id));
        updatedSale.Items.First(i => i.Id == createResult.Items[0].Id).IsCancelled.Should().BeTrue();
    }

    [Fact]
    public async Task Create_User_And_Sale_Full_Flow()
    {
        var createUserCommand = new CreateUserCommand
        {
            Username = "FlowUser",
            Email = "flow@test.com",
            Password = "P@ssw0rd!1",
            Phone = "+5511999888777",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var userResult = await Mediator.Send(createUserCommand);
        userResult.Should().NotBeNull();

        var createSaleCommand = new CreateSaleCommand
        {
            SaleNumber = "FLOW-002",
            SaleDate = DateTime.UtcNow,
            CustomerId = userResult.Id,
            CustomerName = userResult.Username,
            BranchId = Guid.NewGuid(),
            BranchName = "Main Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Beer",
                    Quantity = 4,
                    UnitPrice = 10m
                }
            }
        };

        var saleResult = await Mediator.Send(createSaleCommand);
        saleResult.Should().NotBeNull();
        saleResult.CustomerName.Should().Be("FlowUser");
        saleResult.Items[0].Discount.Should().Be(4m); // 4 * 10 * 10%
        saleResult.TotalAmount.Should().Be(36m); // 40 - 4
    }
}
