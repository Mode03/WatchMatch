namespace WatchMatch.Api.Entities;

public class MovieCandidate
{
    public Guid Id { get; set; }

    public Guid MovieNightId { get; set; }
    public MovieNight MovieNight { get; set; } = null!;

    public int TmdbMovieId { get; set; }

    public Guid? AddedById { get; set; }
    public ApplicationUser? AddedBy { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}