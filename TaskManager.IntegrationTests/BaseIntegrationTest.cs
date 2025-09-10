using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.CrossCutting.Data;
using TaskManager.IoC;
using Microsoft.Extensions.Hosting;

namespace TaskManager.IntegrationTests
{
    public class BaseIntegrationTest : IClassFixture<WebApplicationFactory<Program>>
    {
        protected readonly WebApplicationFactory<Program> Factory;
        protected readonly HttpClient Client;
        protected readonly string DatabaseName;

        public BaseIntegrationTest(WebApplicationFactory<Program> factory)
        {
            DatabaseName = "TestDb_" + Guid.NewGuid().ToString();
            
            Factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<TaskDbContext>));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddDbContext<TaskDbContext>(options =>
                    {
                        options.UseInMemoryDatabase(DatabaseName);
                    });
                });
            });

            Client = Factory.CreateClient();
        }

        protected async Task<T?> DeserializeResponse<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(content);
        }

        protected StringContent CreateJsonContent<T>(T obj)
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
            return new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        }

        protected async Task ClearDatabaseAsync()
        {
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
            context.Tasks.RemoveRange(context.Tasks);
            await context.SaveChangesAsync();
        }
    }
}
