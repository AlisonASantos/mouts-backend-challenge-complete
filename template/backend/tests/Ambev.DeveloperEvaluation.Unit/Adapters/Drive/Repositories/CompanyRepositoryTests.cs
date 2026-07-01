using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drive.Repositories
{
    public class CompanyRepositoryTests
    {
        private DefaultContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<DefaultContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new DefaultContext(options);
        }

        [Fact]
        public async Task GetByTitleAsync_Should_Return_Company_When_Exists()
        {
            using var context = CreateContext();
            var repository = new CompanyRepository(context);

            var company = new Company
            {
                Name = "Ambev",
                Cnpj = "12345678000190",
                SocialReason = "Ambev S.A."
            };
            await context.Companys.AddAsync(company);
            await context.SaveChangesAsync();

            var result = await repository.GetByTitleAsync("Ambev");

            Assert.NotNull(result);
            Assert.Equal("Ambev", result!.Name);
            Assert.Equal("12345678000190", result.Cnpj);
            Assert.Equal("Ambev S.A.", result.SocialReason);
            Assert.Empty(result.Branches);
        }

        [Fact]
        public async Task GetByTitleAsync_Should_Return_Null_When_NotFound()
        {
            using var context = CreateContext();
            var repository = new CompanyRepository(context);

            var result = await repository.GetByTitleAsync("NonExisting");

            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_Should_Insert_Company()
        {
            using var context = CreateContext();
            var repository = new CompanyRepository(context);

            var company = new Company
            {
                Name = "Heineken",
                Cnpj = "98765432000110",
                SocialReason = "Heineken Brasil Ltda"
            };
            await repository.CreateAsync(company);
            await context.SaveChangesAsync();

            var result = await context.Companys.FirstOrDefaultAsync(c => c.Name == "Heineken");

            Assert.NotNull(result);
            Assert.Equal("Heineken", result!.Name);
            Assert.Equal("98765432000110", result.Cnpj);
            Assert.Equal("Heineken Brasil Ltda", result.SocialReason);
            Assert.Empty(result.Branches);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Company_When_Exists()
        {
            using var context = CreateContext();
            var repository = new CompanyRepository(context);

            var company = new Company
            {
                Name = "Skol",
                Cnpj = "11222333000144",
                SocialReason = "Skol Brasil Ltda"
            };
            await context.Companys.AddAsync(company);
            await context.SaveChangesAsync();

            var result = await repository.GetByIdAsync(company.Id);

            Assert.NotNull(result);
            Assert.Equal("Skol", result!.Name);
            Assert.Equal("11222333000144", result.Cnpj);
            Assert.Equal("Skol Brasil Ltda", result.SocialReason);
            Assert.Empty(result.Branches);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Null_When_NotFound()
        {
            using var context = CreateContext();
            var repository = new CompanyRepository(context);

            var result = await repository.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }
    }
}