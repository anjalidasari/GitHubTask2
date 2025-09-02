using GitHubTask.Models;

namespace GitHubTask
{
    public interface IGitHubService
    {
        Task<IReadOnlyList<GitHub>> GetReposAsync(int page, int pageSize = 10, CancellationToken cancellationToken = default);
    }
}
