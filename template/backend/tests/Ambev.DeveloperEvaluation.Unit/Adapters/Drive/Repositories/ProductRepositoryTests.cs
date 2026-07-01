using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drive.Repositories
{
    public class ProductRepositoryTests
    {
        private DefaultContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<DefaultContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new DefaultContext(options);
        }

        [Fact]
        public async Task GetByTitleAsync_Should_Return_Product_When_Exists()
        {
            using var context = CreateContext();
            var repository = new ProductRepository(context);

            var product = new Product { Title = "Beer", Description = "Cold beer", Price = 10.50m };
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            var result = await repository.GetByTitleAsync("Beer");

            Assert.NotNull(result);
            Assert.Equal("Beer", result!.Title);
        }

        [Fact]
        public async Task GetByTitleAsync_Should_Return_Null_When_NotFound()
        {
            using var context = CreateContext();
            var repository = new ProductRepository(context);

            var result = await repository.GetByTitleAsync("NonExisting");

            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_Should_Insert_Product()
        {
            using var context = CreateContext();
            var repository = new ProductRepository(context);

            var product = new Product { Title = "Whisky", Description = "12 years old", Price = 150.00m };
            await repository.CreateAsync(product);
            await context.SaveChangesAsync();

            var result = await context.Products.FirstOrDefaultAsync(p => p.Title == "Whisky");

            Assert.NotNull(result);
            Assert.Equal("Whisky", result!.Title);
            Assert.Equal(150.00m, result.Price);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Product_When_Exists()
        {
            using var context = CreateContext();
            var repository = new ProductRepository(context);

            var product = new Product { Title = "Vodka", Description = "Premium vodka", Price = 99.90m };
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            var result = await repository.GetByIdAsync(product.Id);

            Assert.NotNull(result);
            Assert.Equal("Vodka", result!.Title);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Null_When_NotFound()
        {
            using var context = CreateContext();
            var repository = new ProductRepository(context);

            var result = await repository.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }
    }
}