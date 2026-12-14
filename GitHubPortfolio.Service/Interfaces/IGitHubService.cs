using GitHubPortfolio.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service.Interfaces
{
    public interface IGitHubService
    {
        Task<string> GetCurrentUserAsync();
        Task<List<RepositoryDto>> GetPortfolioAsync();
        Task<List<RepositorySearchResultDto>> SearchRepositoriesAsync(string? repositoryName = null, string? language = null, string? username = null);


    }
}
