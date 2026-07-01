using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drive.Repositories
{
    public class CartRepositoryTests
    {
        private DefaultContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<DefaultContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new DefaultContext(options);
        }

        private async Task<(User, Product, Company, Branch)> CreateDependencies(DefaultContext context)
        {
            var company = new Company { Name = "Company1", Cnpj = "12345678901234", SocialReason = "Social Reason" };
            await context.Companys.AddAsync(company);

            var branch = new Branch { Name = "Branch1", CompanyId = company.Id, Address = "Addr", City = "City", State = "State", Cnpj = "98765432100001" };
            await context.Branshs.AddAsync(branch);

            var user = new User { Username = "User1", Email = "user1@mail.com", Password = "123456" };
            await context.Users.AddAsync(user);

            var product = new Product { Title = "Product1", Description = "Desc", Price = 100 };
            await context.Products.AddAsync(product);

            await context.SaveChangesAsync();

            return (user, product, company, branch);
        }

        [Fact]
        public async Task AddCart_Should_Add_Cart_To_Database()
        {
            using var context = CreateContext();
            var repository = new CartRepository(context);

            var (user, product, company, branch) = await CreateDependencies(context);

            var cart = new Cart
            {
                UserId = user.Id,
                Product = product,
                ProductId = product.Id,
                CompanyId = company.Id,
                BranchId = branch.Id,
                CartDate = DateTime.UtcNow,
                TotalAmount = 100,
                QuantityOfProducts = 2,
                Discount = 10,
                DiscountTotalValue = 10,
                OriginalTotalValue = 110,
                Status = CartStatus.Created
            };

            var result = await repository.CreateAsync(cart);
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.UserId);
        }

        [Fact]
        public async Task GetCartById_Should_Return_Cart_When_Exists()
        {
            using var context = CreateContext();
            var repository = new CartRepository(context);

            var (user, product, company, branch) = await CreateDependencies(context);

            var cart = new Cart
            {
                UserId = user.Id,
                Product = product,
                ProductId = product.Id,
                CompanyId = company.Id,
                BranchId = branch.Id,
                CartDate = DateTime.UtcNow,
                TotalAmount = 100,
                QuantityOfProducts = 2,
                Discount = 10,
                DiscountTotalValue = 10,
                OriginalTotalValue = 110,
                Status = CartStatus.Created
            };
            await repository.CreateAsync(cart);

            var fetched = await repository.GetByIdAsync(cart.Id);
            Assert.NotNull(fetched);
            Assert.Equal(cart.Id, fetched!.Id);
        }

        [Fact]
        public async Task ListCarts_Should_Return_All_Carts()
        {
            using var context = CreateContext();
            var repository = new CartRepository(context);

            var (user, product, company, branch) = await CreateDependencies(context);

            await repository.CreateAsync(new Cart
            {
                UserId = user.Id,
                Product = product,
                ProductId = product.Id,
                CompanyId = company.Id,
                BranchId = branch.Id,
                CartDate = DateTime.UtcNow,
                TotalAmount = 100,
                QuantityOfProducts = 2,
                Discount = 5,
                DiscountTotalValue = 5,
                OriginalTotalValue = 105,
                Status = CartStatus.Created
            });

            await repository.CreateAsync(new Cart
            {
                UserId = user.Id,
                Product = product,
                ProductId = product.Id,
                CompanyId = company.Id,
                BranchId = branch.Id,
                CartDate = DateTime.UtcNow,
                TotalAmount = 200,
                QuantityOfProducts = 1,
                Discount = 0,
                DiscountTotalValue = 0,
                OriginalTotalValue = 200,
                Status = CartStatus.Created
            });

            var list = await repository.ListAsync();
            Assert.Equal(2, list.Count);
        }

        [Fact]
        public async Task UpdateCart_Should_Update_Cart()
        {
            using var context = CreateContext();
            var repository = new CartRepository(context);

            var (user, product, company, branch) = await CreateDependencies(context);

            var cart = new Cart
            {
                UserId = user.Id,
                Product = product,
                ProductId = product.Id,
                CompanyId = company.Id,
                BranchId = branch.Id,
                CartDate = DateTime.UtcNow,
                TotalAmount = 100,
                QuantityOfProducts = 2,
                Discount = 10,
                DiscountTotalValue = 10,
                OriginalTotalValue = 110,
                Status = CartStatus.Created
            };
            await repository.CreateAsync(cart);

            cart.TotalAmount = 150;
            var updated = await repository.UpdateAsync(cart.Id, cart);
            Assert.Equal(150, updated.TotalAmount);
        }

        [Fact]
        public async Task DeleteCart_Should_Remove_Cart()
        {
            using var context = CreateContext();
            var repository = new CartRepository(context);

            var (user, product, company, branch) = await CreateDependencies(context);

            var cart = new Cart
            {
                UserId = user.Id,
                Product = product,
                ProductId = product.Id,
                CompanyId = company.Id,
                BranchId = branch.Id,
                CartDate = DateTime.UtcNow,
                TotalAmount = 100,
                QuantityOfProducts = 2,
                Discount = 10,
                DiscountTotalValue = 10,
                OriginalTotalValue = 110,
                Status = CartStatus.Created
            };
            await repository.CreateAsync(cart);

            var deleted = await repository.DeleteAsync(cart.Id);
            Assert.True(deleted);

            var fetched = await repository.GetByIdAsync(cart.Id);
            Assert.Null(fetched);
        }
    }
}