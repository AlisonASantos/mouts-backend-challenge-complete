using Ambev.DeveloperEvaluation.Domain.Entities;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Entities
{
    public class SaleItemTests
    {
        [Fact]
        public void CalculateDiscount_LessThan4Items_ShouldHaveNoDiscount()
        {
            var item = new SaleItem { Quantity = 3, UnitPrice = 100m };
            item.CalculateDiscount();

            Assert.Equal(0m, item.Discount);
            Assert.Equal(300m, item.TotalAmount);
        }

        [Fact]
        public void CalculateDiscount_Exactly4Items_ShouldHave10PercentDiscount()
        {
            var item = new SaleItem { Quantity = 4, UnitPrice = 100m };
            item.CalculateDiscount();

            Assert.Equal(40m, item.Discount);
            Assert.Equal(360m, item.TotalAmount);
        }

        [Fact]
        public void CalculateDiscount_9Items_ShouldHave10PercentDiscount()
        {
            var item = new SaleItem { Quantity = 9, UnitPrice = 100m };
            item.CalculateDiscount();

            Assert.Equal(90m, item.Discount);
            Assert.Equal(810m, item.TotalAmount);
        }

        [Fact]
        public void CalculateDiscount_10Items_ShouldHave20PercentDiscount()
        {
            var item = new SaleItem { Quantity = 10, UnitPrice = 100m };
            item.CalculateDiscount();

            Assert.Equal(200m, item.Discount);
            Assert.Equal(800m, item.TotalAmount);
        }

        [Fact]
        public void CalculateDiscount_20Items_ShouldHave20PercentDiscount()
        {
            var item = new SaleItem { Quantity = 20, UnitPrice = 50m };
            item.CalculateDiscount();

            Assert.Equal(200m, item.Discount);
            Assert.Equal(800m, item.TotalAmount);
        }

        [Fact]
        public void CalculateDiscount_MoreThan20Items_ShouldThrowException()
        {
            var item = new SaleItem { Quantity = 21, UnitPrice = 100m };

            Assert.Throws<InvalidOperationException>(() => item.CalculateDiscount());
        }

        [Fact]
        public void CalculateDiscount_1Item_ShouldHaveNoDiscount()
        {
            var item = new SaleItem { Quantity = 1, UnitPrice = 50m };
            item.CalculateDiscount();

            Assert.Equal(0m, item.Discount);
            Assert.Equal(50m, item.TotalAmount);
        }

        [Fact]
        public void Cancel_ShouldSetIsCancelledToTrue()
        {
            var item = new SaleItem { Quantity = 5, UnitPrice = 10m, IsCancelled = false };
            item.Cancel();

            Assert.True(item.IsCancelled);
        }

        [Fact]
        public void CalculateDiscount_5Items_ShouldApply10PercentDiscount()
        {
            var item = new SaleItem { Quantity = 5, UnitPrice = 20m };
            item.CalculateDiscount();

            Assert.Equal(10m, item.Discount);
            Assert.Equal(90m, item.TotalAmount);
        }

        [Fact]
        public void CalculateDiscount_15Items_ShouldApply20PercentDiscount()
        {
            var item = new SaleItem { Quantity = 15, UnitPrice = 10m };
            item.CalculateDiscount();

            Assert.Equal(30m, item.Discount);
            Assert.Equal(120m, item.TotalAmount);
        }
    }
}
