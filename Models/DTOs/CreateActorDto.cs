namespace movies_site_scraper.Models.DTOs;

public class CreateActorDto
{
    public string Name { get; set; } = string.Empty;
    public int Rank { get; set; }
    public string? ImageUrl { get; set; }
    public string? ProfileUrl { get; set; }
    public List<string>? KnownFor { get; set; }
    public string? Bio { get; set; }
}

