using movies_site_scraper.Models.Domain;
using movies_site_scraper.Services.Interfaces;

namespace movies_site_scraper.Services.Implementations;

public class ScraperService : IScraperService
{
    private readonly IScraperProvider _scraperProvider;
    private readonly ILogger<ScraperService> _logger;

    public ScraperService(
        IScraperProvider scraperProvider,
        ILogger<ScraperService> logger)
    {
        _scraperProvider = scraperProvider;
        _logger = logger;
    }

    public async Task<List<Actor>> ScrapeActorsAsync()
    {
        try
        {
            _logger.LogInformation("Starting to scrape actors from {Provider}", _scraperProvider.ProviderName);
            
            var actors = await _scraperProvider.ScrapeActorsAsync();
            
            _logger.LogInformation("Successfully scraped {Count} actors from {Provider}", 
                actors.Count, _scraperProvider.ProviderName);
            
            return actors;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping actors from {Provider}", _scraperProvider.ProviderName);
            throw;
        }
    }
}

