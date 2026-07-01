using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM.Mapping;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drive.Mapping
{
    public class BranchConfigurationTests
    {
        [Fact]
        public void BranchConfiguration_Should_Configure_Entity()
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

            var model = context.Model.FindEntityType(typeof(Branch));
            Assert.NotNull(model);

            // Verifica o nome da tabela
            Assert.Equal("Branches", model!.GetTableName());

            // Verifica constraints das propriedades
            var nameProp = model.FindProperty(nameof(Branch.Name));
            Assert.Equal(100, nameProp!.GetMaxLength());
            Assert.False(nameProp.IsNullable);

            var addressProp = model.FindProperty(nameof(Branch.Address));
            Assert.Equal(255, addressProp!.GetMaxLength());
            Assert.False(addressProp.IsNullable);

            var cityProp = model.FindProperty(nameof(Branch.City));
            Assert.Equal(100, cityProp!.GetMaxLength());
            Assert.False(cityProp.IsNullable);

            var stateProp = model.FindProperty(nameof(Branch.State));
            Assert.Equal(50, stateProp!.GetMaxLength());
            Assert.False(stateProp.IsNullable);

            var cnpjProp = model.FindProperty(nameof(Branch.Cnpj));
            Assert.Equal(14, cnpjProp!.GetMaxLength());
            Assert.False(cnpjProp.IsNullable);

            // Verifica relacionamento com Company
            var companyFk = model.FindProperty(nameof(Branch.CompanyId));
            Assert.NotNull(companyFk);
        }

        private class TestDbContext : DbContext
        {
            public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

            public DbSet<Branch> Branches => Set<Branch>();
            public DbSet<Company> Companies => Set<Company>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.ApplyConfiguration(new BranchConfiguration());
                base.OnModelCreating(modelBuilder);
            }
        }
    }
}