namespace movies_site_scraper.Models.Domain;

public class Actor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Rank { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string ProfileUrl { get; set; } = string.Empty;
    public List<string> KnownFor { get; set; } = new();
    public string Bio { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string Source { get; set; } = "IMDb";
}

