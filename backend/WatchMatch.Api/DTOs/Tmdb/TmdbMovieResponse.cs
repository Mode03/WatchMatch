namespace WatchMatch.Api.DTOs.Tmdb;

public class TmdbMovieResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Overview { get; set; } = string.Empty;
}
