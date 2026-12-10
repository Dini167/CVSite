namespace CVSite.Service.Models;

public class PortfolioRepository
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string HtmlUrl { get; set; } = string.Empty;
    public string? Homepage { get; set; }
    public int Stars { get; set; }
    public int PullRequestsCount { get; set; }
    public DateTimeOffset? LastCommitDate { get; set; }
    public List<string> Languages { get; set; } = new();
}