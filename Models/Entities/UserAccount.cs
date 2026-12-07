using System.Text.Json.Serialization;

namespace Moviewrap.Models.Entities;

public class UserAccount
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("display_name")]
    public string DisplayName { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("has_completed_onboarding")]
    public bool HasCompletedOnboarding { get; set; }

    [JsonPropertyName("preferred_genre_ids")]
    public List<int> PreferredGenreIds { get; set; } = new();

    [JsonPropertyName("default_sort")]
    public string DefaultSort { get; set; } = "popularity.desc";

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
}
