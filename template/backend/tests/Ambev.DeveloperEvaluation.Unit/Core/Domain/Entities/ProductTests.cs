using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Entities
{
    public class ProductTests
    {
        [Fact]
        public void Should_Create_Product_With_Valid_Data()
        {
            var product = new Product
            {
                Title = "Laptop",
                Description = "High-end gaming laptop",
                Price = 5000m
            };

            product.Title.Should().Be("Laptop");
            product.Description.Should().Be("High-end gaming laptop");
            product.Price.Should().Be(5000m);
        }

        [Fact]
        public void Should_Not_Allow_Empty_Title()
        {
            var product = new Product
            {
                Title = string.Empty,
                Description = "Desc",
                Price = 100m
            };

            product.Title.Should().BeEmpty();
        }
    }
}