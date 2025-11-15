using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using movies_site_scraper.Data;
using movies_site_scraper.Services.Interfaces;

namespace movies_site_scraper.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"TestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ActorDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add a new in-memory database for testing with a consistent name per factory instance
            services.AddDbContext<ActorDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
            });

            // Build the service provider and seed the database
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<ActorDbContext>();
            var scraperService = scopedServices.GetRequiredService<IScraperService>();
            var logger = scopedServices.GetRequiredService<ILogger<DatabaseSeeder>>();

            // Ensure the database is created
            db.Database.EnsureCreated();

            // Seed the database
            try
            {
                var seeder = new DatabaseSeeder(db, scraperService, logger);
                seeder.SeedAsync().Wait();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the test database");
            }
        });
    }
}

