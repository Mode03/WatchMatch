using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using WatchMatch.Api.DTOs.Tmdb;
using WatchMatch.Api.Options;

namespace WatchMatch.Api.Services.Tmdb;

public class TmdbClient : ITmdbClient
{
    private readonly HttpClient _httpClient;
    private readonly TmdbSettings _tmdbSettings;

    public TmdbClient(HttpClient httpClient, IOptions<TmdbSettings> tmdbSettings)
    {
        _httpClient = httpClient;
        _tmdbSettings = tmdbSettings.Value;

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                _tmdbSettings.ReadAccessToken);
    }

    public async Task<TmdbMovieResponse> GetMovieByIdAsync(int tmdbMovieId, CancellationToken cancellationToken)
    {
        var result = await _httpClient.GetFromJsonAsync<TmdbMovieResponse>($"movie/{tmdbMovieId}", cancellationToken);

        if (result == null)
        {
            throw new InvalidOperationException("TMDB returned an empty movie response.");
        }

        return result;
    }
}
