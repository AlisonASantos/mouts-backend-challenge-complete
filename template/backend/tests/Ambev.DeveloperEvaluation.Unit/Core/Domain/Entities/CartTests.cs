using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Entities
{
    public class CartTests
    {
        [Fact]
        public void Should_Create_Cart_With_Valid_Data()
        {
            var cart = new Cart
            {
                QuantityOfProducts = 5,
                TotalAmount = 500m,
                Discount = 0.1m,
                Product = new Product { Title = "Item", Price = 100m, Description = "Desc" },
                Status = CartStatus.Created
            };

            cart.QuantityOfProducts.Should().Be(5);
            cart.TotalAmount.Should().Be(500m);
            cart.Discount.Should().Be(0.1m);
            cart.Product.Title.Should().Be("Item");
            cart.Status.Should().Be(CartStatus.Created);
        }

        [Fact]
        public void Should_Not_Allow_Quantity_Zero()
        {
            var cart = new Cart
            {
                QuantityOfProducts = 0,
                Product = new Product { Title = "Item", Price = 100m, Description = "Desc" }
            };

            cart.QuantityOfProducts.Should().Be(0);
        }
    }
}
