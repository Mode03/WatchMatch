using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using WatchMatch.Api.Options;

namespace WatchMatch.Api.Services.Tmdb;

public class TmdbClient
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
}
