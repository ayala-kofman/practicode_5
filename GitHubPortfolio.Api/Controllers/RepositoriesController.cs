
using GitHubPortfolio.Service.Interfaces;
using GitHubPortfolio.Service.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GitHubPortfolio.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RepositoriesController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public RepositoriesController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<RepositorySearchResultDto>>> Search(
            [FromQuery] string? repositoryName = null,
            [FromQuery] string? language = null,
            [FromQuery] string? username = null)
        {
            var results = await _gitHubService.SearchRepositoriesAsync(
                repositoryName,
                language,
                username
            );

            return Ok(results);
        }
    }
}

