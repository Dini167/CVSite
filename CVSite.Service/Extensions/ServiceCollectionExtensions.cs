using CVSite.Service.Configuration;
using CVSite.Service.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CVSite.Service.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGitHubServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<GitHubOptions>(configuration.GetSection(GitHubOptions.SectionName));

        services.AddMemoryCache();

        services.AddScoped<IGitHubService, GitHubService>();
        services.Decorate<IGitHubService, CachedGitHubService>();

        return services;
    }
}