using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service.DTOs
{
    public class RepositorySearchResultDto
    {
        public string Name { get; set; } = string.Empty;

        public string Owner { get; set; } = string.Empty;

        public string RepositoryUrl { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Language { get; set; }

        public int Stars { get; set; }
    }
}
