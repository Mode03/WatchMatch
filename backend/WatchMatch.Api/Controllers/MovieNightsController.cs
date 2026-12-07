using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WatchMatch.Api.DTOs.MovieNights;
using WatchMatch.Api.Services.MovieNights;

namespace WatchMatch.Api.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class MovieNightsController : ControllerBase
{
    private readonly IMovieNightService _movieNightService;

    public MovieNightsController(IMovieNightService movieNightService)
    {
        _movieNightService = movieNightService;
    }


    [HttpPost("groups/{groupId:guid}/movie-nights")]
    public async Task<ActionResult<MovieNightResponse>> Create(Guid groupId, CreateMovieNightRequest request, CancellationToken cancellationToken)
    {
        var response = await _movieNightService.CreateAsync(groupId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("movie-nights/{id:guid}")]
    public async Task<ActionResult<MovieNightResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _movieNightService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpGet("groups/{groupId:guid}/movie-nights")]
    public async Task<ActionResult<List<MovieNightResponse>>> GetByGroupId(Guid groupId, CancellationToken cancellationToken)
    {
        var response = await _movieNightService.GetByGroupIdAsync(groupId, cancellationToken);
        return Ok(response);
    }

    [HttpPut("movie-nights/{id:guid}")]
    public async Task<ActionResult<MovieNightResponse>> Update(Guid id, UpdateMovieNightRequest request, CancellationToken cancellationToken)
    {
        var response = await _movieNightService.UpdateAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("movie-nights/{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _movieNightService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
