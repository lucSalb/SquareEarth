using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SquareEarth.Application.Abstractions;
using SquareEarth.Application.Services;
using SquareEarth.Infrastructure.Implementations;
using System;
using System.Collections.Generic;
using System.Text;

namespace SquareEarth.Infrastructure
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection service, IConfiguration configuration)
        {

            var connString = configuration.GetConnectionString("CONN_STRING") ?? throw new InvalidOperationException("Connection string not configured.");

            service.AddScoped<IListOfPointsRepository, ListOfPointsRepository>();
            service.AddScoped<IPointsRepository, PointsRepository>();
            service.AddScoped<ICoordinatesServices, CoordinateServices>();
            service.AddDbContext<DatabaseContext>(options => options.UseSqlite(connString));
            return service;
        }

        public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
        {
            await using var scope = serviceProvider.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            await context.Database.MigrateAsync();
        }
    }
}
