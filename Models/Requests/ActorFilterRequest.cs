namespace movies_site_scraper.Models.Requests;

public class ActorFilterRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Name { get; set; }
    public int? RankFrom { get; set; }
    public int? RankTo { get; set; }
}

