using Xunit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Ambev.DeveloperEvaluation.ORM.Mapping;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Tests.Adapters.Drive.Infrastructure.ORM.Mapping
{
    public class UserConfigurationTests
    {
        [Fact]
        public void UserConfiguration_Should_Configure_Entity()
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

            var model = context.Model.FindEntityType(typeof(User));
            Assert.NotNull(model);

            // Verifica o nome da tabela
            Assert.Equal("Users", model!.GetTableName());

            // Verifica constraints das propriedades
            var usernameProp = model.FindProperty(nameof(User.Username));
            Assert.Equal(50, usernameProp!.GetMaxLength());
            Assert.False(usernameProp.IsNullable);

            var emailProp = model.FindProperty(nameof(User.Email));
            Assert.Equal(100, emailProp!.GetMaxLength());
            Assert.False(emailProp.IsNullable);

            var passwordProp = model.FindProperty(nameof(User.Password));
            Assert.Equal(100, passwordProp!.GetMaxLength());
            Assert.False(passwordProp.IsNullable);

            var phoneProp = model.FindProperty(nameof(User.Phone));
            Assert.Equal(20, phoneProp!.GetMaxLength());
        }

        private class TestDbContext : DbContext
        {
            public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

            public DbSet<User> Users => Set<User>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.ApplyConfiguration(new UserConfiguration());
                base.OnModelCreating(modelBuilder);
            }
        }
    }
}
