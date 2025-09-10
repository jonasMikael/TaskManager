using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using TaskManager.CrossCutting.Interfaces.Repositories;
using TaskManager.CrossCutting.Interfaces.Services;
using TaskManager.Repository;
using TaskManager.Service;
using TaskManager.CrossCutting.Data;

namespace TaskManager.IoC
{
    public static class Bootstrapper
    {
        public static void ConfigurePhiManagement(this IServiceCollection services, IConfiguration configuration)
        {
            ConfigureDatabase(services, configuration);
            ConfigureRepositories(services, configuration);
            ConfigureServices(services);
        }

        public static void EnsureDatabaseCreated(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
                context.Database.EnsureCreated();
            }
        }

        private static void ConfigureDatabase(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<TaskDbContext>(options =>
                options.UseInMemoryDatabase("TaskManagerDb"));
        }

        private static void ConfigureRepositories(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ITaskRepository, TaskRepository>();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddScoped<ITaskService, TaskService>();
        }
    }
}
