using System.Text.Json.Serialization;

namespace Moviewrap.Models.Entities;

public class HistoryEntry
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("user_id")]
    public Guid UserId { get; set; }

    [JsonPropertyName("tmdb_movie_id")]
    public int TmdbMovieId { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; set; }

    [JsonPropertyName("watched_at")]
    public DateTime WatchedAt { get; set; }

    [JsonPropertyName("note")]
    public string Note { get; set; } = string.Empty;
}
