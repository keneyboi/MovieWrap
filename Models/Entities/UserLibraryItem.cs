using System.Text.Json.Serialization;

namespace Moviewrap.Models.Entities;

public class UserLibraryItem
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

    [JsonPropertyName("genres")]
    public string Genres { get; set; } = string.Empty;

    [JsonPropertyName("release_year")]
    public int? ReleaseYear { get; set; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; set; }

    [JsonPropertyName("collection_name")]
    public string CollectionName { get; set; } = "Favorites";

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
}
