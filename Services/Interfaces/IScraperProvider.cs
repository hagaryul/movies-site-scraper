using movies_site_scraper.Models.Domain;

namespace movies_site_scraper.Services.Interfaces;

public interface IScraperProvider
{
    string ProviderName { get; }
    Task<List<Actor>> ScrapeActorsAsync();
}

