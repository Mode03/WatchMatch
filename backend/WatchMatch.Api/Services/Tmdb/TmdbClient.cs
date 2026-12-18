using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using WatchMatch.Api.DTOs.Tmdb;
using WatchMatch.Api.Exceptions;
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
        if (tmdbMovieId <= 0)
        {
            throw new BadRequestException("TMDB movie ID must be greater than zero.");
        }

        try
        {
            using var response = await _httpClient.GetAsync($"movie/{tmdbMovieId}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new NotFoundException("Movie was not found.");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalServiceException($"TMDB returned HTTP {(int)response.StatusCode}.");
            }

            var result = await response.Content.ReadFromJsonAsync<TmdbMovieResponse>(cancellationToken: cancellationToken);

            if (result == null)
            {
                throw new ExternalServiceException("TMDB returned an empty movie response.");
            }

            return result;
        }
        catch (HttpRequestException exception)
        {
            throw new ExternalServiceException("Could not communicate with TMDB.", exception);
        }
        catch (JsonException exception)
        {
            throw new ExternalServiceException("TMDB returned an invalid movie response.", exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ExternalServiceException("TMDB request timed out.", exception);
        }
    }
}
