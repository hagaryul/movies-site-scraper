using movies_site_scraper.Models.Domain;

namespace movies_site_scraper.Services.Interfaces;

public interface IScraperService
{
    Task<List<Actor>> ScrapeActorsAsync();
}

