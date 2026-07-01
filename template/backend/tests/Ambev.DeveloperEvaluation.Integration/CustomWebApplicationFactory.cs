using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.WebApi;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using StackExchange.Redis;

namespace Ambev.DeveloperEvaluation.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "InMemory",
                ["ConnectionStrings:RedisConnection"] = "localhost:6379",
                ["Jwt:SecretKey"] = "YourSuperSecretKeyForJwtTokenGenerationThatShouldBeAtLeast32BytesLong"
            });
        });

        builder.ConfigureServices(services =>
        {
            var descriptorsToRemove = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<DefaultContext>) ||
                    d.ServiceType == typeof(IConnectionMultiplexer) ||
                    d.ServiceType == typeof(IDatabase))
                .ToList();

            foreach (var descriptor in descriptorsToRemove)
                services.Remove(descriptor);

            services.AddDbContext<DefaultContext>(options =>
                options.UseInMemoryDatabase("IntegrationTestDb_" + Guid.NewGuid().ToString()));

            var mockMultiplexer = Substitute.For<IConnectionMultiplexer>();
            var mockDatabase = Substitute.For<IDatabase>();
            mockMultiplexer.GetDatabase(Arg.Any<int>(), Arg.Any<string>()).Returns(mockDatabase);

            services.AddSingleton<IConnectionMultiplexer>(mockMultiplexer);
            services.AddSingleton<IDatabase>(mockDatabase);
        });

        builder.UseEnvironment("Development");
    }
}
