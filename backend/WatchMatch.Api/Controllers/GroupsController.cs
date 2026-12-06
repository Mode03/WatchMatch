using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WatchMatch.Api.DTOs.Groups;
using WatchMatch.Api.Services.Groups;

namespace WatchMatch.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly IMovieGroupService _movieGroupService;

    public GroupsController(IMovieGroupService movieGroupService)
    {
        _movieGroupService = movieGroupService;
    }

    [HttpPost]
    public async Task<ActionResult<GroupResponse>> Create(CreateGroupRequest request, CancellationToken cancellationToken)
    {
        var response = await _movieGroupService.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response); // TODO: tvarkyti, kai turesime GetById
    }
}
