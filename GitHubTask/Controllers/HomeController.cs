using Microsoft.AspNetCore.Mvc;
using GitHubTask.Models;
using GitHubTask.Services; 
using Microsoft.Extensions.Logging;

namespace GitHubTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGitHubService _gitHubService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IGitHubService gitHubService, ILogger<HomeController> logger)
        {
            _gitHubService = gitHubService;
            _logger = logger ;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var repos = await _gitHubService.GetReposAsync(1);
                return View(repos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load GitHub repositories for Index page.");
                return View(Enumerable.Empty<GitHub>());
            }
        }

        public async Task<IActionResult> LoadMore(int page, string sortBy = "stars", string sortOrder = "desc", CancellationToken cancellationToken = default)
        {
            var repos = await _gitHubService.GetReposAsync(page);

            repos = sortBy.ToLower() switch
            {
                "name" => sortOrder == "asc" ? repos.OrderBy(r => r.Name).ToList() : repos.OrderByDescending(r => r.Name).ToList(),
                "stars" => sortOrder == "asc" ? repos.OrderBy(r => r.Stars).ToList() : repos.OrderByDescending(r => r.Stars).ToList(),
                _ => repos
            };

            return PartialView("PartialList", repos);
        }


    }
}
