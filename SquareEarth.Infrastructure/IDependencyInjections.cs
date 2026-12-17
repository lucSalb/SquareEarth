using Microsoft.Data.Sqlite;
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
        /// <summary>
        /// Register DI services of infrastructure
        /// </summary>
        /// <param name="service"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {

            var connString = configuration.GetConnectionString("CONN_STRING") ?? throw new InvalidOperationException("Connection string not configured.");

            services.AddScoped<IListOfPointsRepository, ListOfPointsRepository>();
            services.AddScoped<IPointsRepository, PointsRepository>();
            services.AddDbContext<DatabaseContext>(options => options.UseSqlite(connString));
            return services;
        }
        /// <summary>
        /// Innitiates database
        /// </summary>
        /// <param name="serviceProvider"></param>
        /// <returns></returns>
        public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
        {
            await using var scope = serviceProvider.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

            var databaseFile = new SqliteConnectionStringBuilder(context.Database.GetConnectionString()).DataSource;
            var folder = Path.GetDirectoryName(databaseFile);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            await context.Database.MigrateAsync(); 
        }
    }
}
