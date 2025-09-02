using System.Text.Json.Serialization;

namespace GitHubTask.Models
{
    public class GitHubResponse
    {
        [JsonPropertyName("items")]
        public List<GitHubItem> Items { get; set; }
    }

    public class GitHubItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("stargazers_count")]
        public int StargazersCount { get; set; }

        [JsonPropertyName("owner")]
        public GitHubOwner Owner { get; set; }
    }

    public class GitHubOwner
    {
        [JsonPropertyName("login")]
        public string Login { get; set; }

        [JsonPropertyName("avatar_url")]
        public string AvatarUrl { get; set; }
    }

    public class GitHub
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Stars { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public string OwnerAvatar { get; set; } = string.Empty;
    }


}


