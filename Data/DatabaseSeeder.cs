using movies_site_scraper.Services.Interfaces;

namespace movies_site_scraper.Data;

public class DatabaseSeeder
{
    private readonly ActorDbContext _context;
    private readonly IScraperService _scraperService;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        ActorDbContext context,
        IScraperService scraperService,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _scraperService = scraperService;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            // Check if database already has data
            if (_context.Actors.Any())
            {
                _logger.LogInformation("Database already contains {Count} actors. Skipping seeding.", _context.Actors.Count());
                return;
            }

            _logger.LogInformation("Starting database seeding from IMDb...");

            // Scrape actors from IMDb
            var actors = await _scraperService.ScrapeActorsAsync();

            if (actors.Any())
            {
                // Add actors to database
                await _context.Actors.AddRangeAsync(actors);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully seeded database with {Count} actors from IMDb", actors.Count);
            }
            else
            {
                _logger.LogWarning("No actors were scraped from IMDb. Database remains empty.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while seeding the database");
            throw;
        }
    }
}

