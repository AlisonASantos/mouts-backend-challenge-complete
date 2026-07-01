using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Ambev.DeveloperEvaluation.IoC.ModuleInitializers;

public class InfrastructureModuleInitializer : IModuleInitializer
{
    public void Initialize(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<DefaultContext>());

        builder.Services.AddScoped<IBaseRepository<User>, BaseRepository<User>>();
        builder.Services.AddScoped<IBaseRepository<Product>, BaseRepository<Product>>();
        builder.Services.AddScoped<IBaseRepository<Company>, BaseRepository<Company>>();
        builder.Services.AddScoped<IBaseRepository<Branch>, BaseRepository<Branch>>();
        builder.Services.AddScoped<IBaseRepository<Cart>, BaseRepository<Cart>>();
        builder.Services.AddScoped<IBaseRepository<Sale>, BaseRepository<Sale>>();
    }
}