namespace TaskManager.Application.ProjectManagement.Projects;

public sealed record ProjectMemberDto(
    Guid UserId,
    bool IsAdministrator,
    bool IsOwner,
    DateTime JoinedAt
);