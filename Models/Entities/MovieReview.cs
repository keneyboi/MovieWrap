using System.Text.Json.Serialization;

namespace Moviewrap.Models.Entities;

public class MovieReview
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("user_id")]
    public Guid UserId { get; set; }

    [JsonPropertyName("user_display_name")]
    public string UserDisplayName { get; set; } = string.Empty;

    [JsonPropertyName("tmdb_movie_id")]
    public int TmdbMovieId { get; set; }

    [JsonPropertyName("movie_title")]
    public string MovieTitle { get; set; } = string.Empty;

    [JsonPropertyName("rating")]
    public int Rating { get; set; }

    [JsonPropertyName("comment")]
    public string Comment { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
}
