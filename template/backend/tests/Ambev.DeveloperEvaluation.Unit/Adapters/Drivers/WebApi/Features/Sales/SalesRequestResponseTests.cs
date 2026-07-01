using Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.ListSales;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Sales
{
    public class SalesRequestResponseTests
    {
        [Fact]
        public void CreateSaleRequest_Should_Set_Properties()
        {
            var request = new CreateSaleRequest
            {
                SaleNumber = "S1",
                SaleDate = new DateTime(2024, 1, 1),
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch",
                Items = new List<CreateSaleItemRequest>
                {
                    new() { ProductId = Guid.NewGuid(), ProductName = "P1", Quantity = 5, UnitPrice = 10 }
                }
            };

            request.SaleNumber.Should().Be("S1");
            request.CustomerName.Should().Be("Customer");
            request.BranchName.Should().Be("Branch");
            request.Items.Should().HaveCount(1);
            request.Items[0].ProductName.Should().Be("P1");
            request.Items[0].Quantity.Should().Be(5);
            request.Items[0].UnitPrice.Should().Be(10);
        }

        [Fact]
        public void CreateSaleResponse_Should_Set_Properties()
        {
            var response = new CreateSaleResponse
            {
                Id = Guid.NewGuid(),
                SaleNumber = "S1",
                SaleDate = DateTime.UtcNow,
                CustomerName = "C",
                BranchName = "B",
                TotalAmount = 100,
                IsCancelled = false,
                Items = new List<SaleItemResponse>
                {
                    new() { Id = Guid.NewGuid(), ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 1, UnitPrice = 100, Discount = 0, TotalAmount = 100, IsCancelled = false }
                }
            };

            response.SaleNumber.Should().Be("S1");
            response.TotalAmount.Should().Be(100);
            response.Items.Should().HaveCount(1);
        }

        [Fact]
        public void GetSaleRequest_Should_Set_Properties()
        {
            var id = Guid.NewGuid();
            var request = new GetSaleRequest { Id = id };
            request.Id.Should().Be(id);
        }

        [Fact]
        public void GetSaleResponse_Should_Set_Properties()
        {
            var response = new GetSaleResponse
            {
                Id = Guid.NewGuid(),
                SaleNumber = "S1",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "C",
                BranchId = Guid.NewGuid(),
                BranchName = "B",
                TotalAmount = 200,
                IsCancelled = false,
                Items = new List<SaleItemResponse>()
            };

            response.SaleNumber.Should().Be("S1");
            response.TotalAmount.Should().Be(200);
        }

        [Fact]
        public void ListSalesResponse_Should_Set_Properties()
        {
            var response = new ListSalesResponse
            {
                Id = Guid.NewGuid(),
                SaleNumber = "S1",
                SaleDate = DateTime.UtcNow,
                CustomerName = "C",
                BranchName = "B",
                TotalAmount = 300,
                IsCancelled = false,
                ItemCount = 3
            };

            response.SaleNumber.Should().Be("S1");
            response.ItemCount.Should().Be(3);
        }

        [Fact]
        public void UpdateSaleRequest_Should_Set_Properties()
        {
            var request = new UpdateSaleRequest
            {
                SaleNumber = "S2",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "C",
                BranchId = Guid.NewGuid(),
                BranchName = "B",
                Items = new List<UpdateSaleItemRequest>
                {
                    new() { Id = Guid.NewGuid(), ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 3, UnitPrice = 50 }
                }
            };

            request.SaleNumber.Should().Be("S2");
            request.Items[0].Id.Should().NotBeNull();
        }

        [Fact]
        public void UpdateSaleResponse_Should_Set_Properties()
        {
            var response = new UpdateSaleResponse
            {
                Id = Guid.NewGuid(),
                SaleNumber = "S2",
                SaleDate = DateTime.UtcNow,
                CustomerName = "C",
                BranchName = "B",
                TotalAmount = 150,
                IsCancelled = false,
                Items = new List<SaleItemResponse>()
            };

            response.SaleNumber.Should().Be("S2");
        }
    }
}
