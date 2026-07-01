using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drive.Repositories
{
    public class BranchRepositoryTests
    {
        private DefaultContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<DefaultContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new DefaultContext(options);
        }

        [Fact]
        public async Task CreateAsync_Should_Add_Branch()
        {
            using var context = CreateContext();
            var repository = new BranchRepository(context);

            var company = new Company { Name = "Company1", Cnpj = "12345678901234", SocialReason = "Social Reason" };
            await context.Companys.AddAsync(company);
            await context.SaveChangesAsync();

            var branch = new Branch
            {
                Name = "Branch1",
                CompanyId = company.Id,
                Address = "Address",
                City = "City",
                State = "State",
                Cnpj = "98765432100001"
            };

            var result = await repository.CreateAsync(branch);
            Assert.NotNull(result);
            Assert.Equal("Branch1", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Branch_When_Exists()
        {
            using var context = CreateContext();
            var repository = new BranchRepository(context);

            var company = new Company { Name = "Company1", Cnpj = "12345678901234", SocialReason = "Social Reason" };
            await context.Companys.AddAsync(company);
            await context.SaveChangesAsync();

            var branch = new Branch
            {
                Name = "Branch2",
                CompanyId = company.Id,
                Address = "Address2",
                City = "City2",
                State = "State2",
                Cnpj = "98765432100002"
            };
            await context.Branshs.AddAsync(branch);
            await context.SaveChangesAsync();

            var result = await repository.GetByIdAsync(branch.Id);
            Assert.NotNull(result);
            Assert.Equal("Branch2", result!.Name);
        }

        [Fact]
        public async Task ListAsync_Should_Return_All_Branches()
        {
            using var context = CreateContext();
            var repository = new BranchRepository(context);

            var company = new Company { Name = "Company1", Cnpj = "12345678901234", SocialReason = "Social Reason" };
            await context.Companys.AddAsync(company);
            await context.SaveChangesAsync();

            await repository.CreateAsync(new Branch { Name = "B1", CompanyId = company.Id, Address = "A", City = "C", State = "S", Cnpj = "0001" });
            await repository.CreateAsync(new Branch { Name = "B2", CompanyId = company.Id, Address = "A", City = "C", State = "S", Cnpj = "0002" });

            var list = await repository.ListAsync();
            Assert.Equal(2, list.Count);
        }

        [Fact]
        public async Task UpdateAsync_Should_Update_Branch()
        {
            using var context = CreateContext();
            var repository = new BranchRepository(context);

            var company = new Company { Name = "Company1", Cnpj = "12345678901234", SocialReason = "Social Reason" };
            await context.Companys.AddAsync(company);
            await context.SaveChangesAsync();

            var branch = new Branch { Name = "Original", CompanyId = company.Id, Address = "Addr", City = "City", State = "State", Cnpj = "0003" };
            await repository.CreateAsync(branch);

            branch.Name = "Updated";
            var updated = await repository.UpdateAsync(branch.Id, branch);

            Assert.Equal("Updated", updated.Name);
        }

        [Fact]
        public async Task DeleteAsync_Should_Remove_Branch()
        {
            using var context = CreateContext();
            var repository = new BranchRepository(context);

            var company = new Company { Name = "Company1", Cnpj = "12345678901234", SocialReason = "Social Reason" };
            await context.Companys.AddAsync(company);
            await context.SaveChangesAsync();

            var branch = new Branch { Name = "ToDelete", CompanyId = company.Id, Address = "Addr", City = "City", State = "State", Cnpj = "0004" };
            await repository.CreateAsync(branch);

            var result = await repository.DeleteAsync(branch.Id);
            Assert.True(result);

            var deleted = await repository.GetByIdAsync(branch.Id);
            Assert.Null(deleted);
        }
    }
}