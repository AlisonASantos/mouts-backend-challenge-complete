using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM.Mapping;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drive.Mapping
{
    public class CartConfigurationTests
    {
        [Fact]
        public void CartConfiguration_Should_Configure_Entity()
        {
            // Inicializa SQLite in-memory
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<TestDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new TestDbContext(options);

            // Cria as tabelas
            context.Database.EnsureCreated();

            var model = context.Model.FindEntityType(typeof(Cart));
            Assert.NotNull(model);

            // Verifica o nome da tabela
            Assert.Equal("Carts", model!.GetTableName());

            // Verifica propriedades
            var totalAmountProp = model.FindProperty(nameof(Cart.TotalAmount));
            Assert.Equal("decimal(18,2)", totalAmountProp!.GetColumnType());
            Assert.False(totalAmountProp.IsNullable);

            var quantityProp = model.FindProperty(nameof(Cart.QuantityOfProducts));
            Assert.False(quantityProp!.IsNullable);

            var discountProp = model.FindProperty(nameof(Cart.Discount));
            Assert.Equal("decimal(18,2)", discountProp!.GetColumnType());

            var discountTotalProp = model.FindProperty(nameof(Cart.DiscountTotalValue));
            Assert.Equal("decimal(18,2)", discountTotalProp!.GetColumnType());

            var originalTotalProp = model.FindProperty(nameof(Cart.OriginalTotalValue));
            Assert.Equal("decimal(18,2)", originalTotalProp!.GetColumnType());

            var statusProp = model.FindProperty(nameof(Cart.Status));
            Assert.False(statusProp!.IsNullable);

            // Verifica relacionamentos
            var productFk = model.FindProperty(nameof(Cart.ProductId));
            Assert.NotNull(productFk);

            var userFk = model.FindProperty(nameof(Cart.UserId));
            Assert.NotNull(userFk);

            var branchFk = model.FindProperty(nameof(Cart.BranchId));
            Assert.NotNull(branchFk);
        }

        private class TestDbContext : DbContext
        {
            public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

            public DbSet<Cart> Carts => Set<Cart>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.ApplyConfiguration(new CartConfiguration());
                base.OnModelCreating(modelBuilder);
            }
        }
    }
}