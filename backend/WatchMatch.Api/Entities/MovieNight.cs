using WatchMatch.Api.Entities.Enums;

namespace WatchMatch.Api.Entities;

public class MovieNight
{
    public Guid Id { get; set; }

    public Guid GroupId { get; set; }
    public MovieGroup Group { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public MovieNightStatus Status { get; set; } = MovieNightStatus.Open;

    public Guid? SelectedMovieCandidateId { get; set; }
    public MovieCandidate? SelectedMovieCandidate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MovieCandidate> Candidates { get; set; } = new List<MovieCandidate>();
}