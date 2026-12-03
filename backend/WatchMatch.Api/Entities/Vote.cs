namespace WatchMatch.Api.Entities;

public class Vote
{
    public Guid Id { get; set; }

    public Guid MovieCandidateId { get; set; }
    public MovieCandidate MovieCandidate { get; set; } = null!;

    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}