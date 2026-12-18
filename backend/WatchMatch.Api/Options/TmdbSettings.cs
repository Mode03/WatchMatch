namespace WatchMatch.Api.Options;

public class TmdbSettings
{
    public const string SectionName = "Tmdb";

    public string ReadAccessToken { get; set; } = string.Empty;
}
