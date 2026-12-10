using CVSite.Service.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CVSite.Service.Services;

public class CachedGitHubService : IGitHubService
{
    private const string PortfolioCacheKey = "portfolio";

    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;

    public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<IReadOnlyList<PortfolioRepository>> GetPortfolioAsync()
    {
        var lastActivity = await _inner.GetLastUserActivityAsync();

        if (_cache.TryGetValue(PortfolioCacheKey, out PortfolioCacheEntry? entry)
            && entry is not null
            && entry.LastActivity == lastActivity)
        {
            return entry.Portfolio;
        }

        var portfolio = await _inner.GetPortfolioAsync();
        _cache.Set(PortfolioCacheKey, new PortfolioCacheEntry(portfolio, lastActivity));

        return portfolio;
    }

    public Task<IReadOnlyList<RepositorySearchResult>> SearchRepositoriesAsync(SearchCriteria criteria)
    {
        return _inner.SearchRepositoriesAsync(criteria);
    }

    public Task<DateTimeOffset?> GetLastUserActivityAsync()
    {
        return _inner.GetLastUserActivityAsync();
    }

    private record PortfolioCacheEntry(IReadOnlyList<PortfolioRepository> Portfolio, DateTimeOffset? LastActivity);
}