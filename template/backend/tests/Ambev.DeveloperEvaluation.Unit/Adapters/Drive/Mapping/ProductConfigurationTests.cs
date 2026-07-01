using Xunit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Ambev.DeveloperEvaluation.ORM.Mapping;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Tests.Adapters.Drive.Infrastructure.ORM.Mapping
{
    public class ProductConfigurationTests
    {
        [Fact]
        public void ProductConfiguration_Should_Configure_Entity()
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

            var model = context.Model.FindEntityType(typeof(Product));
            Assert.NotNull(model);

            // Verifica o nome da tabela
            Assert.Equal("Products", model!.GetTableName());

            // Verifica propriedades configuradas
            var titleProp = model.FindProperty(nameof(Product.Title));
            Assert.Equal(50, titleProp!.GetMaxLength());
            Assert.False(titleProp.IsNullable);

            var descriptionProp = model.FindProperty(nameof(Product.Description));
            Assert.Equal(200, descriptionProp!.GetMaxLength());
            Assert.False(descriptionProp.IsNullable);

            var priceProp = model.FindProperty(nameof(Product.Price));
            Assert.Equal("decimal(18,2)", priceProp!.GetColumnType());
            Assert.False(priceProp.IsNullable);
        }

        private class TestDbContext : DbContext
        {
            public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

            public DbSet<Product> Products => Set<Product>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.ApplyConfiguration(new ProductConfiguration());
                base.OnModelCreating(modelBuilder);
            }
        }
    }
}