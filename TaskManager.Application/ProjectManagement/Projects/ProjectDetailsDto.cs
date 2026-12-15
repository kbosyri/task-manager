namespace TaskManager.Application.ProjectManagement.Projects;

public sealed record ProjectDetailsDto(
    Guid Id,
    string Name,
    string? Description,
    Guid OwnerId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IReadOnlyList<ProjectMemberDto> Members
);