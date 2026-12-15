using TaskManager.Application.ProjectManagement.Abstractions;

namespace TaskManager.Application.ProjectManagement.Projects;

public sealed class GetUserProjectsUseCase
{
    private readonly IProjectRepository _projectRepository;

    public GetUserProjectsUseCase(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<IReadOnlyList<ProjectSummaryDto>> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var projects = await _projectRepository.GetForUserAsync(userId, cancellationToken);

        return projects
            .Select(project => new ProjectSummaryDto(
                project.Id,
                project.Name,
                project.Description,
                project.OwnerId,
                project.CreatedAt,
                project.UpdatedAt))
            .ToList();
    }
}