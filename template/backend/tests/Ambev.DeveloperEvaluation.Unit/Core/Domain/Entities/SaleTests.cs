using Ambev.DeveloperEvaluation.Domain.Entities;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Entities
{
    public class SaleTests
    {
        [Fact]
        public void CalculateTotalAmount_ShouldSumNonCancelledItems()
        {
            var sale = new Sale
            {
                Items = new List<SaleItem>
                {
                    new SaleItem { TotalAmount = 100m, IsCancelled = false },
                    new SaleItem { TotalAmount = 200m, IsCancelled = false },
                    new SaleItem { TotalAmount = 50m, IsCancelled = true }
                }
            };

            sale.CalculateTotalAmount();

            Assert.Equal(300m, sale.TotalAmount);
        }

        [Fact]
        public void Cancel_ShouldSetIsCancelledAndCancelAllItems()
        {
            var sale = new Sale
            {
                Items = new List<SaleItem>
                {
                    new SaleItem { IsCancelled = false },
                    new SaleItem { IsCancelled = false }
                }
            };

            sale.Cancel();

            Assert.True(sale.IsCancelled);
            Assert.All(sale.Items, item => Assert.True(item.IsCancelled));
            Assert.NotNull(sale.UpdatedAt);
        }

        [Fact]
        public void CancelItem_ShouldCancelSpecificItem()
        {
            var itemId = Guid.NewGuid();
            var sale = new Sale
            {
                Items = new List<SaleItem>
                {
                    new SaleItem { Id = itemId, TotalAmount = 100m, IsCancelled = false },
                    new SaleItem { Id = Guid.NewGuid(), TotalAmount = 200m, IsCancelled = false }
                }
            };

            sale.CancelItem(itemId);

            Assert.True(sale.Items.First(i => i.Id == itemId).IsCancelled);
            Assert.Equal(200m, sale.TotalAmount);
        }

        [Fact]
        public void CancelItem_WithInvalidId_ShouldThrowKeyNotFoundException()
        {
            var sale = new Sale
            {
                Items = new List<SaleItem>
                {
                    new SaleItem { Id = Guid.NewGuid(), IsCancelled = false }
                }
            };

            Assert.Throws<KeyNotFoundException>(() => sale.CancelItem(Guid.NewGuid()));
        }

        [Fact]
        public void CalculateTotalAmount_WithNoItems_ShouldBeZero()
        {
            var sale = new Sale { Items = new List<SaleItem>() };
            sale.CalculateTotalAmount();

            Assert.Equal(0m, sale.TotalAmount);
        }

        [Fact]
        public void CalculateTotalAmount_AllCancelled_ShouldBeZero()
        {
            var sale = new Sale
            {
                Items = new List<SaleItem>
                {
                    new SaleItem { TotalAmount = 100m, IsCancelled = true },
                    new SaleItem { TotalAmount = 200m, IsCancelled = true }
                }
            };

            sale.CalculateTotalAmount();

            Assert.Equal(0m, sale.TotalAmount);
        }
    }
}
