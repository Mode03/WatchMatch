using WatchMatch.Api.Entities.Enums;

namespace WatchMatch.Api.DTOs.MovieNights;

public class MovieNightResponse
{
    public required Guid Id { get; set; }
    public required Guid GroupId { get; set; }
    public required string Title { get; set; }
    public required MovieNightStatus Status { get; set; }
    public required DateTime CreatedAt { get; set; }
    public Guid? SelectedMovieCandidateId { get; set; }
    public required int CandidateCount { get; set; }
}
