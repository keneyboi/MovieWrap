using System.Net.Http.Headers;
using System.Net.Http.Json;
using Moviewrap.Models.Entities;

namespace Moviewrap.Services;

public class TmdbService
{
    private readonly HttpClient _http;
    private List<TmdbGenre>? _cachedGenres;

    public TmdbService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://api.themoviedb.org/3/");
        var token = config["Tmdb:BearerToken"] ?? config["Tmdb:ApiKey"] ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public static string? GetPosterUrl(string? posterPath, string size = "w500") =>
        string.IsNullOrWhiteSpace(posterPath) ? null : $"https://image.tmdb.org/t/p/{size}{posterPath}";

    public async Task<List<TmdbGenre>> GetGenresAsync()
    {
        if (_cachedGenres is { Count: > 0 })
            return _cachedGenres;

        try
        {
            var res = await _http.GetFromJsonAsync<TmdbGenreResponse>("genre/movie/list?language=en-US");
            _cachedGenres = res?.Genres ?? new();
            return _cachedGenres;
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<TmdbMovieSummary>> GetPopularMoviesAsync(int page = 1)
    {
        try
        {
            var res = await _http.GetFromJsonAsync<TmdbMovieListResponse>($"movie/popular?language=en-US&page={page}");
            return res?.Results ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<TmdbMovieSummary>> SearchMoviesAsync(string query, int page = 1)
    {
        if (string.IsNullOrWhiteSpace(query))
            return await GetPopularMoviesAsync(page);

        try
        {
            var encoded = Uri.EscapeDataString(query.Trim());
            var res = await _http.GetFromJsonAsync<TmdbMovieListResponse>(
                $"search/movie?query={encoded}&include_adult=false&language=en-US&page={page}");
            return res?.Results ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<TmdbMovieSummary>> DiscoverMoviesAsync(
        int? genreId = null,
        int? decade = null,
        string sortBy = "popularity.desc",
        string? withGenresCsv = null,
        int page = 1)
    {
        try
        {
            var queryParams = new List<string>
            {
                "language=en-US",
                "include_adult=false",
                $"page={page}",
                $"sort_by={Uri.EscapeDataString(sortBy)}",
                "vote_count.gte=40"
            };

            if (!string.IsNullOrWhiteSpace(withGenresCsv))
                queryParams.Add($"with_genres={Uri.EscapeDataString(withGenresCsv)}");
            else if (genreId.HasValue && genreId.Value > 0)
                queryParams.Add($"with_genres={genreId.Value}");

            if (decade.HasValue && decade.Value >= 1920)
            {
                queryParams.Add($"primary_release_date.gte={decade.Value}-01-01");
                queryParams.Add($"primary_release_date.lte={decade.Value + 9}-12-31");
            }

            var url = "discover/movie?" + string.Join("&", queryParams);
            var res = await _http.GetFromJsonAsync<TmdbMovieListResponse>(url);
            return res?.Results ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<TmdbMovieDetail?> GetMovieDetailAsync(int tmdbMovieId)
    {
        try
        {
            return await _http.GetFromJsonAsync<TmdbMovieDetail>(
                $"movie/{tmdbMovieId}?append_to_response=credits,videos&language=en-US");
        }
        catch
        {
            return null;
        }
    }
}
