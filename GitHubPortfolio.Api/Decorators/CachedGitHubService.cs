
using GitHubPortfolio.Service.DTOs;
using GitHubPortfolio.Service.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace GitHubPortfolio.Api.Decorators
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _innerService;
        private readonly IMemoryCache _cache;

        private const string CacheKey = "GitHubPortfolio";

        public CachedGitHubService(
            IGitHubService innerService,
            IMemoryCache cache)
        {
            _innerService = innerService;
            _cache = cache;
        }

        public Task<string> GetCurrentUserAsync()
        {
            return _innerService.GetCurrentUserAsync();
        }

        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            if (_cache.TryGetValue(
                CacheKey,
                out List<RepositoryDto>? portfolio)
                && portfolio is not null)
            {
                return portfolio;
            }

            portfolio = await _innerService.GetPortfolioAsync();

            _cache.Set(
                CacheKey,
                portfolio,
                 new MemoryCacheEntryOptions
                 {
                     AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2),
                     SlidingExpiration = TimeSpan.FromMinutes(1)
                 }
            );

            return portfolio;
        }

        public Task<List<RepositorySearchResultDto>>
            SearchRepositoriesAsync(
                string? repositoryName = null,
                string? language = null,
                string? username = null)
        {
            return _innerService.SearchRepositoriesAsync(
                repositoryName,
                language,
                username
            );
        }
    }
}

