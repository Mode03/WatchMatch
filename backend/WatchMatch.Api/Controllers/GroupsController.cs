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
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GroupResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _movieGroupService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<GroupResponse>>> GetMyGroups(CancellationToken cancellationToken)
    {
        var response = await _movieGroupService.GetMyGroupsAsync(cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GroupResponse>> Update(Guid id, UpdateGroupRequest request, CancellationToken cancellationToken)
    {
        var response = await _movieGroupService.UpdateAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _movieGroupService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/members")]
    public async Task<ActionResult<List<GroupMemberResponse>>> GetMembers(Guid id, CancellationToken cancellationToken)
    {
        var response = await _movieGroupService.GetMembersAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost("{id:guid}/members")]
    public async Task<ActionResult<GroupMemberResponse>> AddMember(Guid id, AddGroupMemberRequest request, CancellationToken cancellationToken)
    {
        var response = await _movieGroupService.AddMemberAsync(id, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpDelete("{id:guid}/members/{userId:guid}")]
    public async Task<ActionResult> RemoveMember(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        await _movieGroupService.RemoveMemberAsync(id, userId, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/leave")]
    public async Task<ActionResult> Leave(Guid id, CancellationToken cancellationToken)
    {
        await _movieGroupService.LeaveAsync(id, cancellationToken);
        return NoContent();
    }
}
