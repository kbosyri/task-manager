using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.ProjectManagement.Projects;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly CreateProjectUseCase _createProjectUseCase;
    private readonly GetUserProjectsUseCase _getUserProjectsUseCase;
    private readonly GetProjectDetailsUseCase _getProjectDetailsUseCase;
    private readonly UpdateProjectUseCase _updateProjectUseCase;
    private readonly AddProjectMemberUseCase _addProjectMemberUseCase;
    private readonly RemoveProjectMemberUseCase _removeProjectMemberUseCase;

    public ProjectsController(
        CreateProjectUseCase createProjectUseCase,
        GetUserProjectsUseCase getUserProjectsUseCase,
        GetProjectDetailsUseCase getProjectDetailsUseCase,
        UpdateProjectUseCase updateProjectUseCase,
        AddProjectMemberUseCase addProjectMemberUseCase,
        RemoveProjectMemberUseCase removeProjectMemberUseCase)
    {
        _createProjectUseCase = createProjectUseCase;
        _getUserProjectsUseCase = getUserProjectsUseCase;
        _getProjectDetailsUseCase = getProjectDetailsUseCase;
        _updateProjectUseCase = updateProjectUseCase;
        _addProjectMemberUseCase = addProjectMemberUseCase;
        _removeProjectMemberUseCase = removeProjectMemberUseCase;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var ownerId))
            return Unauthorized();

        var projectId = await _createProjectUseCase.ExecuteAsync(
            ownerId,
            request,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            new { id = projectId });
    }

    [HttpGet]
    public async Task<IActionResult> GetMyProjects(CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var projects = await _getUserProjectsUseCase.ExecuteAsync(userId, cancellationToken);

        return Ok(projects);
    }

    [HttpGet("{projectId:guid}")]
    public async Task<IActionResult> GetById(
        [FromRoute] Guid projectId,
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var project = await _getProjectDetailsUseCase.ExecuteAsync(
            projectId,
            userId,
            cancellationToken);

        if (project is null)
            return NotFound();

        return Ok(project);
    }

    [HttpPut("{projectId:guid}")]
    public async Task<IActionResult> Update(
        [FromRoute] Guid projectId,
        [FromBody] UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var updated = await _updateProjectUseCase.ExecuteAsync(
            projectId,
            userId,
            request,
            cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpPost("{projectId:guid}/members")]
    public async Task<IActionResult> AddMember(
        [FromRoute] Guid projectId,
        [FromBody] AddProjectMemberRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var actorId))
            return Unauthorized();

        var result = await _addProjectMemberUseCase.ExecuteAsync(
            projectId,
            actorId,
            request.UserId,
            cancellationToken);

        return result switch
        {
            AddProjectMemberResult.Added => NoContent(),

            AddProjectMemberResult.ProjectNotFound => NotFound(),

            AddProjectMemberResult.UserNotFound => NotFound(),

            AddProjectMemberResult.AlreadyMember => Conflict(
                "The user is already a member of this project."),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpDelete("{projectId:guid}/members/{memberId:guid}")]
    public async Task<IActionResult> RemoveMember(
        [FromRoute] Guid projectId,
        [FromRoute] Guid memberId,
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var actorId))
            return Unauthorized();

        var result = await _removeProjectMemberUseCase.ExecuteAsync(
            projectId,
            actorId,
            memberId,
            cancellationToken);

        return result switch
        {
            RemoveProjectMemberResult.Removed => NoContent(),

            RemoveProjectMemberResult.ProjectNotFound => NotFound(),

            RemoveProjectMemberResult.MemberNotFound => NotFound(),

            RemoveProjectMemberResult.Forbidden => Forbid(),

            RemoveProjectMemberResult.CannotRemoveOwner =>
                Conflict("The project owner cannot be removed."),

            RemoveProjectMemberResult.CannotRemoveAdministrator =>
                Forbid(),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}