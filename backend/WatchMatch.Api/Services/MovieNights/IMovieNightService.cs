using WatchMatch.Api.DTOs.MovieNights;

namespace WatchMatch.Api.Services.MovieNights;

public interface IMovieNightService
{
    Task<MovieNightResponse> CreateAsync(Guid groupId, CreateMovieNightRequest request, CancellationToken cancellationToken);
    Task<List<MovieNightResponse>> GetByGroupIdAsync(Guid groupId, CancellationToken cancellationToken);
    Task<MovieNightResponse> GetByIdAsync(Guid movieNightId, CancellationToken cancellationToken);
}
