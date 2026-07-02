using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Mappers.Sales;
using Ambev.DeveloperEvaluation.Application.UseCases.Sales;
using Ambev.DeveloperEvaluation.Application.UseCases.Users;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using StackExchange.Redis;

namespace Ambev.DeveloperEvaluation.Integration;

public abstract class IntegrationTestBase : IDisposable
{
    protected readonly ServiceProvider ServiceProvider;
    protected readonly DefaultContext DbContext;
    protected readonly IMediator Mediator;

    protected IntegrationTestBase()
    {
        var services = new ServiceCollection();

        services.AddDbContext<DefaultContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IBranchRepository, BranchRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();
        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton(Substitute.For<IDatabase>());

        services.AddAutoMapper(
            typeof(CreateSaleProfile).Assembly,
            typeof(Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser.CreateUserProfile).Assembly
        );

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(
                typeof(CreateSaleHandler).Assembly,
                typeof(CreateUserHandler).Assembly
            );
        });

        services.AddLogging(builder => builder.AddConsole());

        ServiceProvider = services.BuildServiceProvider();
        DbContext = ServiceProvider.GetRequiredService<DefaultContext>();
        Mediator = ServiceProvider.GetRequiredService<IMediator>();
    }

    public void Dispose()
    {
        DbContext?.Dispose();
        ServiceProvider?.Dispose();
    }
}
