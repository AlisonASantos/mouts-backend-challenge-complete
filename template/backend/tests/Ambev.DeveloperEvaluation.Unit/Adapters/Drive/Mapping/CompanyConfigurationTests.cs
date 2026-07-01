using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drive.Mapping
{
    public class CompanyConfigurationTests
    {
        [Fact]
        public void CompanyConfiguration_Should_Configure_Entity()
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

            var model = context.Model.FindEntityType(typeof(Company));
            Assert.NotNull(model);

            // Verifica o nome da tabela
            Assert.Equal("Companies", model!.GetTableName());

            // Verifica constraints das propriedades
            var nameProp = model.FindProperty(nameof(Company.Name));
            Assert.Equal(100, nameProp!.GetMaxLength());
            Assert.False(nameProp.IsNullable);

            var cnpjProp = model.FindProperty(nameof(Company.Cnpj));
            Assert.Equal(14, cnpjProp!.GetMaxLength());
            Assert.False(cnpjProp.IsNullable);

            var socialReasonProp = model.FindProperty(nameof(Company.SocialReason));
            Assert.Equal(255, socialReasonProp!.GetMaxLength());
            Assert.False(socialReasonProp.IsNullable);
        }

        private class TestDbContext : DbContext
        {
            public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

            public DbSet<Company> Companies => Set<Company>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.ApplyConfiguration(new CompanyConfiguration());
                base.OnModelCreating(modelBuilder);
            }
        }
    }
}
