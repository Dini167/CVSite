using CVSite.Service.Models;
using CVSite.Service.Services;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    [HttpGet("portfolio")]
    public async Task<ActionResult<IReadOnlyList<PortfolioRepository>>> GetPortfolio()
    {
        var portfolio = await _gitHubService.GetPortfolioAsync();
        return Ok(portfolio);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<RepositorySearchResult>>> SearchRepositories([FromQuery] SearchCriteria criteria)
    {
        try
        {
            var results = await _gitHubService.SearchRepositoriesAsync(criteria);
            return Ok(results);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}