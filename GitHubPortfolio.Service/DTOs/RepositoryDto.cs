using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service.DTOs
{
    public class RepositoryDto
    {
        public string Name { get; set; } = string.Empty;

        public string RepositoryUrl { get; set; } = string.Empty;

        public string? Homepage { get; set; }

        public List<string> Languages { get; set; } = new();

        public DateTimeOffset? LastCommit { get; set; }

        public int Stars { get; set; }

        public int PullRequestsCount { get; set; }
    }
}
