using WatchMatch.Api.DTOs.Tmdb;

namespace WatchMatch.Api.Services.Tmdb;

public interface ITmdbClient
{
    Task<TmdbMovieResponse> GetMovieByIdAsync(int tmdbMovieId, CancellationToken cancellationToken);
}
