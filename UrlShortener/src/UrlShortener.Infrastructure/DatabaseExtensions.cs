using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Runtime.CompilerServices;
using UrlShortener.Infrastructure.Persistence;

namespace UrlShortener.Infrastructure
{
    public static class DatabaseExtensions
    {
        public static IHost MigrateDatabase(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            
            var services = scope.ServiceProvider;
            
            var context = services.GetRequiredService<ApplicationDbContext>();
            
            context.Database.Migrate();

            return host;
        }
    }
}
