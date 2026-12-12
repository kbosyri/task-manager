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

    public ProjectsController(CreateProjectUseCase createProjectUseCase)
    {
        _createProjectUseCase = createProjectUseCase;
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
}