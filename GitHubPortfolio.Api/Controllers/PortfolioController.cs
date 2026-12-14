
using GitHubPortfolio.Service.Interfaces;
using GitHubPortfolio.Service.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GitHubPortfolio.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public PortfolioController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet]
        public async Task<ActionResult<List<RepositoryDto>>> GetPortfolio()
        {
            var portfolio = await _gitHubService.GetPortfolioAsync();

            return Ok(portfolio);
        }
    }
}

