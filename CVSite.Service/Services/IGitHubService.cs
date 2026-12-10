using CVSite.Service.Models;

namespace CVSite.Service.Services;

public interface IGitHubService
{
    Task<IReadOnlyList<PortfolioRepository>> GetPortfolioAsync();
    Task<IReadOnlyList<RepositorySearchResult>> SearchRepositoriesAsync(SearchCriteria criteria);
    Task<DateTimeOffset?> GetLastUserActivityAsync();
}