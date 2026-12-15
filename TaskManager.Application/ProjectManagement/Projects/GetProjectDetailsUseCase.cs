using TaskManager.Application.ProjectManagement.Abstractions;

namespace TaskManager.Application.ProjectManagement.Projects;

public sealed class GetProjectDetailsUseCase
{
    private readonly IProjectRepository _projectRepository;

    public GetProjectDetailsUseCase(
        IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectDetailsDto?> ExecuteAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetForUserByIdAsync(
            projectId,
            userId,
            cancellationToken);

        if (project is null)
            return null;

        var members = project.Memberships
            .Select(membership => new ProjectMemberDto(
                membership.UserId,
                membership.IsAdministrator,
                membership.UserId == project.OwnerId,
                membership.JoinedAt))
            .ToList();

        return new ProjectDetailsDto(
            project.Id,
            project.Name,
            project.Description,
            project.OwnerId,
            project.CreatedAt,
            project.UpdatedAt,
            members);
    }
}