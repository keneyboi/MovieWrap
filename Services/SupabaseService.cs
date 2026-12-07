using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Moviewrap.Models.Entities;

namespace Moviewrap.Services;

public class SupabaseService
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public SupabaseService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _baseUrl = (config["Supabase:Url"] ?? string.Empty).TrimEnd('/');
        var anonKey = config["Supabase:AnonKey"] ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(_baseUrl))
        {
            _http.BaseAddress = new Uri($"{_baseUrl}/rest/v1/");
        }

        if (!string.IsNullOrWhiteSpace(anonKey))
        {
            _http.DefaultRequestHeaders.Remove("apikey");
            _http.DefaultRequestHeaders.Add("apikey", anonKey);
            if (!anonKey.StartsWith("sb_", StringComparison.OrdinalIgnoreCase))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", anonKey);
            }
        }
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_baseUrl);

    // -------------------- AUTH & USERS --------------------

    public async Task<UserAccount?> GetUserByEmailAsync(string email)
    {
        var encoded = Uri.EscapeDataString(email.Trim().ToLowerInvariant());
        var list = await _http.GetFromJsonAsync<List<UserAccount>>(
            $"app_users?email=eq.{encoded}&select=*&limit=1", JsonOpts);
        return list?.FirstOrDefault();
    }

    public async Task<(UserAccount? User, string? Error)> LoginAsync(string email, string password)
    {
        try
        {
            var user = await GetUserByEmailAsync(email);
            if (user is null || user.Password != password)
                return (null, "Invalid email or password.");
            return (user, null);
        }
        catch (Exception ex)
        {
            return (null, $"Connection error: {ex.Message}");
        }
    }

    public async Task<(UserAccount? User, string? Error)> RegisterAsync(string displayName, string email, string password)
    {
        try
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            var existing = await GetUserByEmailAsync(normalizedEmail);
            if (existing is not null)
                return (null, "An account with that email already exists.");

            var payload = new
            {
                display_name = displayName.Trim(),
                email = normalizedEmail,
                password,
                has_completed_onboarding = false,
                preferred_genre_ids = Array.Empty<int>(),
                default_sort = "popularity.desc"
            };

            var created = await PostAsync<UserAccount>("app_users", payload);
            return created is not null
                ? (created, null)
                : (null, "Could not create account. Verify Supabase schema is applied.");
        }
        catch (Exception ex)
        {
            return (null, $"Registration error: {ex.Message}");
        }
    }

    public async Task<UserAccount?> CompleteOnboardingAsync(Guid userId, List<int> preferredGenreIds)
    {
        var payload = new
        {
            has_completed_onboarding = true,
            preferred_genre_ids = preferredGenreIds.Distinct().ToArray()
        };
        return await PatchAsync<UserAccount>($"app_users?id=eq.{userId}", payload);
    }

    public async Task<UserAccount?> UpdateUserSettingsAsync(Guid userId, string displayName, List<int> preferredGenreIds, string defaultSort)
    {
        var payload = new
        {
            display_name = displayName.Trim(),
            preferred_genre_ids = preferredGenreIds.Distinct().ToArray(),
            default_sort = defaultSort
        };
        return await PatchAsync<UserAccount>($"app_users?id=eq.{userId}", payload);
    }

    // -------------------- USER LIBRARY --------------------

    public async Task<List<UserLibraryItem>> GetLibraryAsync(Guid userId)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<UserLibraryItem>>(
                $"user_library?user_id=eq.{userId}&order=created_at.desc", JsonOpts) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<UserLibraryItem?> UpsertLibraryItemAsync(
        Guid userId,
        int tmdbMovieId,
        string title,
        string? posterPath,
        string genres,
        int? releaseYear,
        double voteAverage,
        string collectionName = "Favorites")
    {
        var payload = new
        {
            user_id = userId,
            tmdb_movie_id = tmdbMovieId,
            title,
            poster_path = posterPath,
            genres,
            release_year = releaseYear,
            vote_average = Math.Round(voteAverage, 2),
            collection_name = collectionName
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, "user_library?on_conflict=user_id,tmdb_movie_id")
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        req.Headers.Add("Prefer", "resolution=merge-duplicates,return=representation");

        using var res = await _http.SendAsync(req);
        if (!res.IsSuccessStatusCode) return null;
        var items = await res.Content.ReadFromJsonAsync<List<UserLibraryItem>>(JsonOpts);
        return items?.FirstOrDefault();
    }

    public async Task<UserLibraryItem?> UpdateLibraryCollectionAsync(Guid itemId, string collectionName)
    {
        return await PatchAsync<UserLibraryItem>($"user_library?id=eq.{itemId}", new { collection_name = collectionName });
    }

    public async Task<bool> DeleteLibraryItemAsync(Guid itemId)
    {
        using var res = await _http.DeleteAsync($"user_library?id=eq.{itemId}");
        return res.IsSuccessStatusCode;
    }

    // -------------------- WATCH HISTORY --------------------

    public async Task<List<HistoryEntry>> GetHistoryAsync(Guid userId)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<HistoryEntry>>(
                $"watch_history?user_id=eq.{userId}&order=watched_at.desc", JsonOpts) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<HistoryEntry?> AddHistoryEntryAsync(Guid userId, int tmdbMovieId, string title, string? posterPath, string note = "")
    {
        var payload = new
        {
            user_id = userId,
            tmdb_movie_id = tmdbMovieId,
            title,
            poster_path = posterPath,
            watched_at = DateTime.UtcNow,
            note
        };
        return await PostAsync<HistoryEntry>("watch_history", payload);
    }

    public async Task<bool> DeleteHistoryEntryAsync(Guid entryId)
    {
        using var res = await _http.DeleteAsync($"watch_history?id=eq.{entryId}");
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> ClearHistoryAsync(Guid userId)
    {
        using var res = await _http.DeleteAsync($"watch_history?user_id=eq.{userId}");
        return res.IsSuccessStatusCode;
    }

    // -------------------- REVIEWS --------------------

    public async Task<List<MovieReview>> GetReviewsForMovieAsync(int tmdbMovieId)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<MovieReview>>(
                $"movie_reviews?tmdb_movie_id=eq.{tmdbMovieId}&order=created_at.desc", JsonOpts) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<MovieReview>> GetAllReviewsAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<MovieReview>>(
                "movie_reviews?order=created_at.desc", JsonOpts) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<MovieReview?> AddReviewAsync(Guid userId, string userDisplayName, int tmdbMovieId, string movieTitle, int rating, string comment)
    {
        var payload = new
        {
            user_id = userId,
            user_display_name = userDisplayName,
            tmdb_movie_id = tmdbMovieId,
            movie_title = movieTitle,
            rating,
            comment = comment.Trim()
        };
        return await PostAsync<MovieReview>("movie_reviews", payload);
    }

    // -------------------- HELPERS --------------------

    private async Task<T?> PostAsync<T>(string path, object payload)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        req.Headers.Add("Prefer", "return=representation");

        using var res = await _http.SendAsync(req);
        if (!res.IsSuccessStatusCode) return default;
        var list = await res.Content.ReadFromJsonAsync<List<T>>(JsonOpts);
        return list is { Count: > 0 } ? list[0] : default;
    }

    private async Task<T?> PatchAsync<T>(string path, object payload)
    {
        using var req = new HttpRequestMessage(HttpMethod.Patch, path)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        req.Headers.Add("Prefer", "return=representation");

        using var res = await _http.SendAsync(req);
        if (!res.IsSuccessStatusCode) return default;
        var list = await res.Content.ReadFromJsonAsync<List<T>>(JsonOpts);
        return list is { Count: > 0 } ? list[0] : default;
    }
}
