using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tests.Adapters.Drive.Infrastructure.ORM.Repositories
{
    public class UserRepositoryTests
    {
        private DefaultContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<DefaultContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new DefaultContext(options);
        }

        [Fact]
        public async Task GetByEmailAsync_Should_Return_User_When_Exists()
        {
            using var context = CreateContext();
            var repository = new UserRepository(context);

            var user = new User { Username = "test", Email = "test@mail.com", Password = "123456" };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            var result = await repository.GetByEmailAsync("test@mail.com");

            Assert.NotNull(result);
            Assert.Equal("test@mail.com", result!.Email);
        }

        [Fact]
        public async Task GetByEmailAsync_Should_Return_Null_When_NotFound()
        {
            using var context = CreateContext();
            var repository = new UserRepository(context);

            var result = await repository.GetByEmailAsync("notfound@mail.com");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByUserNameAsync_Should_Return_User_When_Exists()
        {
            using var context = CreateContext();
            var repository = new UserRepository(context);

            var user = new User { Username = "username", Email = "mail@mail.com", Password = "123456" };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            var result = await repository.GetByUserNameAsync("username");

            Assert.NotNull(result);
            Assert.Equal("username", result.Username);
        }

        [Fact]
        public async Task GetByUserNameAsync_Should_Return_Null_When_NotFound()
        {
            using var context = CreateContext();
            var repository = new UserRepository(context);

            var result = await repository.GetByUserNameAsync("missing");

            Assert.Null(result);
        }
    }
}
