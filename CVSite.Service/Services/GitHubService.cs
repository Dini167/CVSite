using CVSite.Service.Configuration;
using CVSite.Service.Models;
using Microsoft.Extensions.Options;
using Octokit;

namespace CVSite.Service.Services;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly GitHubOptions _options;

    public GitHubService(IOptions<GitHubOptions> options)
    {
        _options = options.Value;

        _client = new GitHubClient(new ProductHeaderValue("CVSite"))
        {
            Credentials = new Credentials(_options.Token)
        };
    }

    public async Task<IReadOnlyList<PortfolioRepository>> GetPortfolioAsync()
    {
        var repositories = await _client.Repository.GetAllForUser(_options.UserName);

        var portfolio = await Task.WhenAll(repositories.Select(BuildPortfolioRepositoryAsync));

        return portfolio.OrderByDescending(r => r.LastCommitDate).ToList();
    }

    public async Task<IReadOnlyList<RepositorySearchResult>> SearchRepositoriesAsync(SearchCriteria criteria)
    {
        if (string.IsNullOrWhiteSpace(criteria.RepositoryName) &&
            string.IsNullOrWhiteSpace(criteria.Language) &&
            string.IsNullOrWhiteSpace(criteria.UserName))
        {
            throw new ArgumentException("יש להזין לפחות קריטריון חיפוש אחד");
        }

        var request = string.IsNullOrWhiteSpace(criteria.RepositoryName)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(criteria.RepositoryName) { In = new[] { InQualifier.Name } };

        if (!string.IsNullOrWhiteSpace(criteria.UserName))
        {
            request.User = criteria.UserName;
        }

        if (!string.IsNullOrWhiteSpace(criteria.Language))
        {
            if (!Enum.TryParse<Language>(criteria.Language, ignoreCase: true, out var language))
            {
                throw new ArgumentException($"שפת הפיתוח '{criteria.Language}' אינה מוכרת");
            }

            request.Language = language;
        }

        var result = await _client.Search.SearchRepo(request);

        return result.Items.Select(r => new RepositorySearchResult
        {
            Name = r.Name,
            Owner = r.Owner.Login,
            Description = r.Description,
            Language = r.Language,
            Stars = r.StargazersCount,
            HtmlUrl = r.HtmlUrl
        }).ToList();
    }
    public async Task<DateTimeOffset?> GetLastUserActivityAsync()
    {
        var events = await _client.Activity.Events.GetAllUserPerformed(_options.UserName,
            new ApiOptions { PageSize = 1, PageCount = 1 });

        return events.FirstOrDefault()?.CreatedAt;
    }
    private async Task<PortfolioRepository> BuildPortfolioRepositoryAsync(Repository repo)
    {
        var owner = repo.Owner.Login;

        var languagesTask = _client.Repository.GetAllLanguages(owner, repo.Name);
        var pullRequestsTask = _client.PullRequest.GetAllForRepository(owner, repo.Name,
            new PullRequestRequest { State = ItemStateFilter.All });
        var lastCommitTask = GetLastCommitDateAsync(owner, repo.Name);

        await Task.WhenAll(languagesTask, pullRequestsTask, lastCommitTask);

        return new PortfolioRepository
        {
            Name = repo.Name,
            Description = repo.Description,
            HtmlUrl = repo.HtmlUrl,
            Homepage = string.IsNullOrWhiteSpace(repo.Homepage) ? null : repo.Homepage,
            Stars = repo.StargazersCount,
            PullRequestsCount = (await pullRequestsTask).Count,
            LastCommitDate = await lastCommitTask,
            Languages = (await languagesTask).Select(l => l.Name).ToList()
        };
    }

    private async Task<DateTimeOffset?> GetLastCommitDateAsync(string owner, string repoName)
    {
        try
        {
            var commits = await _client.Repository.Commit.GetAll(owner, repoName,
                new ApiOptions { PageSize = 1, PageCount = 1 });

            return commits.FirstOrDefault()?.Commit.Author.Date;
        }
        catch (ApiException)
        {
            return null; // repository ריק, בלי קומיטים
        }
    }
}