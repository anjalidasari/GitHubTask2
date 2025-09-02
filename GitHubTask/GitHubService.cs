using GitHubTask.Models;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net.Http.Json;

namespace GitHubTask.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly HttpClient _http;
        private readonly ILogger<GitHubService> _logger;

        public GitHubService(HttpClient httpClient, ILogger<GitHubService> logger)
        {
            _http = httpClient;
            _logger = logger;

            _http.DefaultRequestHeaders.UserAgent.ParseAdd("GitHubTaskApp/1.0");
        }

        public async Task<IReadOnlyList<GitHub>> GetReposAsync(int page, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var since = DateTime.UtcNow.AddDays(-10).ToString("yyyy-MM-dd");
            var url = $"https://api.github.com/search/repositories?q=created:>{since}&sort=stars&order=desc&page={page}&per_page={pageSize}";

            try
            {
                using var response = await _http.GetAsync(url, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("GitHub API call failed with status {StatusCode}", response.StatusCode);
                    return Array.Empty<GitHub>();
                }

                var json = await response.Content.ReadFromJsonAsync<GitHubResponse>(cancellationToken: cancellationToken);

                return json?.Items?.Select(item => new GitHub
                {
                    Name = item.Name,
                    Description = item.Description,
                    Stars = item.StargazersCount,
                    OwnerName = item.Owner.Login,
                    OwnerAvatar = item.Owner.AvatarUrl
                }).ToList() ?? new List<GitHub>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching GitHub repos");
                return Array.Empty<GitHub>();
            }

        }
    }
}

   