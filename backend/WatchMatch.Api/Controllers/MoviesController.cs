using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WatchMatch.Api.DTOs.Tmdb;
using WatchMatch.Api.Services.Tmdb;

namespace WatchMatch.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly ITmdbClient _tmdbClient;

    public MoviesController(ITmdbClient tmdbClient)
    {
        _tmdbClient = tmdbClient;
    }

    [HttpGet("{tmdbMovieId:int}")]
    public async Task<ActionResult<TmdbMovieResponse>> GetById(int tmdbMovieId, CancellationToken cancellationToken)
    {
        var result = await _tmdbClient.GetMovieByIdAsync(tmdbMovieId, cancellationToken);
        return Ok(result);
    }
}
