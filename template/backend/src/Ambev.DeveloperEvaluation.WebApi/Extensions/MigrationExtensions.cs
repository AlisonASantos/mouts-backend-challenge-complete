using Ambev.DeveloperEvaluation.ORM;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.WebApi.Extensions
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this IApplicationBuilder app) 
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();

            using DefaultContext dbcontext = scope.ServiceProvider.GetService<DefaultContext>();

            if (dbcontext.Database.IsRelational())
                dbcontext.Database.Migrate();
            else
                dbcontext.Database.EnsureCreated();
        }
    }
}
