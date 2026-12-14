
using GitHubPortfolio.Service.Interfaces;
using GitHubPortfolio.Service.Options;
using Microsoft.Extensions.Options;
using GitHubPortfolio.Service.DTOs;
using Octokit;

namespace GitHubPortfolio.Service.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _authenticatedClient;
        private readonly GitHubClient _publicClient;
        private readonly string _username;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _username = options.Value.Username;

            _authenticatedClient = new GitHubClient(
                new ProductHeaderValue("GitHubPortfolio")
            );

            _authenticatedClient.Credentials =
                new Credentials(options.Value.Token);

            _publicClient = new GitHubClient(
                new ProductHeaderValue("GitHubPortfolio")
            );
        }

        public async Task<string> GetCurrentUserAsync()
        {
            var user = await _authenticatedClient.User.Current();

            return user.Login;
        }

        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            var repositories = await _authenticatedClient
                .Repository.GetAllForUser(_username);

            var portfolio = new List<RepositoryDto>();

            foreach (var repo in repositories)
            {
                if (repo.Private)
                {
                    continue;
                }

                var languages = await _authenticatedClient
                    .Repository.GetAllLanguages(repo.Id);

                DateTimeOffset? lastCommit = null;

                try
                {
                    var commits = await _authenticatedClient
                        .Repository.Commit.GetAll(
                            repo.Id,
                            new CommitRequest(),
                            new ApiOptions
                            {
                                PageSize = 1,
                                PageCount = 1
                            });

                    lastCommit = commits.FirstOrDefault()
                        ?.Commit.Committer.Date;
                }
                catch (ApiException ex) when (
                    ex.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    // The repository may be empty.
                }

                var pullRequests = await _authenticatedClient
                    .PullRequest.GetAllForRepository(
                        repo.Id,
                        new PullRequestRequest
                        {
                            State = ItemStateFilter.All
                        });

                var repositoryDto = new RepositoryDto
                {
                    Name = repo.Name,
                    RepositoryUrl = repo.HtmlUrl,
                    Homepage = repo.Homepage,
                    Languages = languages
                        .Select(language => language.Name)
                        .ToList(),
                    LastCommit = lastCommit,
                    Stars = repo.StargazersCount,
                    PullRequestsCount = pullRequests.Count
                };

                portfolio.Add(repositoryDto);
            }

            return portfolio;
        }

        public async Task<List<RepositorySearchResultDto>>
            SearchRepositoriesAsync(
                string? repositoryName = null,
                string? language = null,
                string? username = null)
        {
            var queryParts = new List<string>();

            if (!string.IsNullOrWhiteSpace(repositoryName))
            {
                queryParts.Add($"\"{repositoryName.Trim()}\" in:name");
            }
            
            if (!string.IsNullOrWhiteSpace(language))
            {
                queryParts.Add($"language:{language.Trim()}");
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                queryParts.Add($"user:{username.Trim()}");
            }

            queryParts.Add("is:public");

            var query = string.Join(" ", queryParts);
            var request = new SearchRepositoriesRequest(query)
            {
                Page = 1,
                PerPage = 30
            };

            var result = await _publicClient
                .Search.SearchRepo(request);

            return result.Items
                .Where(repo => !repo.Private)
                .Select(repo => new RepositorySearchResultDto
                {
                    Name = repo.Name,
                    Owner = repo.Owner.Login,
                    RepositoryUrl = repo.HtmlUrl,
                    Description = repo.Description,
                    Language = repo.Language,
                    Stars = repo.StargazersCount
                })
                .ToList();
        }


    }
}