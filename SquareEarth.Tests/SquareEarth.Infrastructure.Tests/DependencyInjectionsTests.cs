using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SquareEarth.Application.Abstractions;
using SquareEarth.Infrastructure;

namespace SquareEarth.Tests.SquareEarth.Infrastructure.Tests
{
    public class DependencyInjectionsTests
    {
        //Success cases
        [Fact]
        public async Task InitializeDatabaseAsync_FolderDoesNotExist_CreatesFolderAndDatabase()
        {
            //Arrange
            var root = Path.Combine(Path.GetTempPath(), $"SquareEarthTests-{Guid.NewGuid()}");
            var file = Path.Combine(root, "Database", "Test.db");
            try
            {
                await using var provider = new ServiceCollection()
                    .AddInfrastructure(Configuration($"Data Source={file};Pooling=False"))
                    .BuildServiceProvider();
                //Act
                await provider.InitializeDatabaseAsync();
                //Assert
                Assert.True(File.Exists(file));
                await using var scope = provider.CreateAsyncScope();
                Assert.Empty(await scope.ServiceProvider.GetRequiredService<IListOfPointsRepository>().GetAllListsOfPointsAsync());
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
            }
        }

        //Failure cases
        [Fact]
        public void AddInfrastructure_MissingConnectionString_ThrowsInvalidOperationException()
        {
            //Act
            var ex = Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddInfrastructure(Configuration(null)));
            //Assert
            Assert.Equal("Connection string not configured.", ex.Message);
        }

        private static IConfiguration Configuration(string? connectionString) => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>() { ["ConnectionStrings:CONN_STRING"] = connectionString })
            .Build();
    }
}
